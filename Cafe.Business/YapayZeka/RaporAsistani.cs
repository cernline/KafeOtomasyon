using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Cafe.Business.Raporlar;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Exceptions;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// Rapor ekranındaki soru kutusunun iş kuralları. Yapay zeka yalnızca soruyu
/// (tür, gün sayısı, limit) niyetine çevirir ve hesaplanmış sonucu cümleye döker.
/// Hesabı her zaman RaporServisi yapar; yapay zekanın metni sorguya dönüşmez.
/// </summary>
public class RaporAsistani
{
    public const string AnlasilamadiMesaji =
        "Bu soruyu anlayamadım. Örnek sorular: \"Bu hafta en çok ne sattık?\", " +
        "\"Dün cirom ne kadardı?\", \"En yoğun saat hangisi?\"";

    public const int EnFazlaSoruUzunlugu = 300;

    private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

    // "1.250,00", "30.11.2026", "7" gibi sayıları yakalar.
    private static readonly Regex SayiDeseni = new Regex(@"\d+(?:[.,]\d+)*");

    private readonly RaporServisi _servis;
    private readonly IAiService _ai;

    public RaporAsistani(CafeDbContext context, IAiService ai)
    {
        _servis = new RaporServisi(context);
        _ai = ai;
    }

    /// <summary>
    /// Soruyu cevaplar. Soru anlaşılamazsa Anlasildi false olur ve "anlayamadım" mesajı döner.
    /// </summary>
    /// <param name="bugun">Raporun bugünü; gün sayısı bugün dahil geriye doğru sayılır.</param>
    public async Task<RaporAsistaniSonucu> CevaplaAsync(string soru, DateTime bugun, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
            throw new ArgumentException("Bir soru yazın.", nameof(soru));
        soru = soru.Trim();
        if (soru.Length > EnFazlaSoruUzunlugu)
            throw new ArgumentException($"Soru en fazla {EnFazlaSoruUzunlugu} karakter olabilir.", nameof(soru));

        // 1. Niyet: yapay zekanın cevabı burada bir kez daha denetlenir.
        AiSonucu<RaporNiyeti> niyetCevabi;
        try
        {
            niyetCevabi = await _ai.RaporNiyetiBelirleAsync(soru, iptal);
        }
        catch (AiYanitiGecersizException)
        {
            return new RaporAsistaniSonucu { Cevap = AnlasilamadiMesaji, NiyetKaynagi = AiKaynagi.Gemini };
        }

        if (!NiyetGecerliMi(niyetCevabi.Deger))
        {
            return new RaporAsistaniSonucu
            {
                Cevap = AnlasilamadiMesaji,
                NiyetKaynagi = niyetCevabi.Kaynak,
                YedekNedeni = niyetCevabi.YedekNedeni
            };
        }

        // 2. Hesap: yalnızca RaporServisi.
        RaporNiyeti niyet = niyetCevabi.Deger;
        RaporHesabi hesap = Hesapla(niyet, bugun);

        var sonuc = new RaporAsistaniSonucu
        {
            Anlasildi = true,
            Niyet = niyet,
            Satirlar = hesap.Satirlar,
            NiyetKaynagi = niyetCevabi.Kaynak,
            YedekNedeni = niyetCevabi.YedekNedeni
        };

        // 3. Cümle: Gemini'nin özeti sayıları bozmadıysa o, yoksa şablon cümle.
        AiSonucu<string>? anlatim = null;
        try
        {
            anlatim = await _ai.RaporuAnlatAsync(soru, hesap.Metin, iptal);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            sonuc.YedekNedeni ??= "Gemini özet yazamadı";
        }

        if (anlatim != null && anlatim.Kaynak == AiKaynagi.Gemini && OzetGecerliMi(anlatim.Deger, hesap.Metin))
        {
            sonuc.Cevap = anlatim.Deger.Trim();
        }
        else
        {
            sonuc.Cevap = hesap.Sablon;
            sonuc.SablonKullanildi = true;
            if (anlatim != null && anlatim.Kaynak == AiKaynagi.Gemini)
                sonuc.YedekNedeni ??= "Gemini özetindeki sayılar hesapla uyuşmadı";
            else if (anlatim != null)
                sonuc.YedekNedeni ??= anlatim.YedekNedeni;
        }

        return sonuc;
    }

    /// <summary>Niyet boş değilse, sınırlar içindeyse ve tür Bilinmiyor değilse true.</summary>
    public static bool NiyetGecerliMi(RaporNiyeti? niyet)
    {
        if (niyet == null)
            return false;
        try
        {
            niyet.Dogrula();
        }
        catch (AiYanitiGecersizException)
        {
            return false;
        }
        return niyet.Tur != RaporTuru.Bilinmiyor;
    }

    /// <summary>
    /// Yapay zekanın özetindeki her sayı hesaplanan metinde de geçiyorsa true.
    /// Böylece özet, kodun hesaplamadığı bir sayı uyduramaz.
    /// </summary>
    public static bool OzetGecerliMi(string? ozet, string hesaplananMetin)
    {
        if (string.IsNullOrWhiteSpace(ozet))
            return false;

        var izinli = new HashSet<string>();
        foreach (Match m in SayiDeseni.Matches(hesaplananMetin))
        {
            foreach (string bicim in SayiBicimleri(m.Value))
                izinli.Add(bicim);
            // "30.11.2026" içindeki 30, 11, 2026 gibi parçalar da tek başına yazılabilir.
            foreach (string parca in m.Value.Split('.', ','))
                izinli.Add(parca);
        }

        foreach (Match m in SayiDeseni.Matches(ozet))
        {
            if (!SayiBicimleri(m.Value).Any(izinli.Contains))
                return false;
        }
        return true;
    }

    /// <summary>"1.250,00" → "1250,00" ve "1250"; "840,50" → yalnızca "840,50".</summary>
    private static List<string> SayiBicimleri(string sayi)
    {
        string noktasiz = sayi.Replace(".", string.Empty);
        var sonuc = new List<string> { noktasiz };

        int virgul = noktasiz.IndexOf(',');
        if (virgul < 0)
            return sonuc;

        string kesir = noktasiz.Substring(virgul + 1);
        if (kesir.All(c => c == '0'))
            sonuc.Add(noktasiz.Substring(0, virgul));
        return sonuc;
    }

    /// <summary>
    /// Niyete göre raporu RaporServisi ile hesaplar. Gün sayısı bugün dahil sayılır:
    /// 1 = yalnızca bugün, 2 = dün ve bugün, 7 = son bir hafta.
    /// </summary>
    public RaporHesabi Hesapla(RaporNiyeti niyet, DateTime bugun)
    {
        DateTime bitis = bugun.Date;
        DateTime baslangic = bitis.AddDays(-(niyet.GunSayisi - 1));

        var hesap = new RaporHesabi { Baslangic = baslangic, Bitis = bitis };
        string kisa = niyet.GunSayisi == 1 ? "Bugün" : $"Son {niyet.GunSayisi} günde";
        string tarihler = niyet.GunSayisi == 1
            ? bitis.ToString("dd.MM.yyyy", Turkce)
            : $"{baslangic.ToString("dd.MM.yyyy", Turkce)} - {bitis.ToString("dd.MM.yyyy", Turkce)}";
        string aralik = $"{kisa} ({tarihler})";

        switch (niyet.Tur)
        {
            case RaporTuru.EnCokSatan:
                EnCokSatanHesapla(hesap, niyet, aralik);
                break;
            case RaporTuru.GunlukCiro:
                CiroHesapla(hesap, niyet, aralik);
                break;
            case RaporTuru.SaatlikYogunluk:
                YogunlukHesapla(hesap, niyet, aralik);
                break;
            case RaporTuru.PersonelSatisi:
                PersonelHesapla(hesap, niyet, aralik);
                break;
            case RaporTuru.Fire:
                FireHesapla(hesap, niyet, aralik);
                break;
            case RaporTuru.KritikStok:
                KritikStokHesapla(hesap, niyet);
                break;
            default:
                throw new ArgumentException("Bilinmeyen rapor türü hesaplanamaz.", nameof(niyet));
        }

        // Yapay zekaya giden metin ekrandaki satırlardan kurulur; ikisi hep aynı sayıları taşır.
        var sb = new StringBuilder();
        sb.AppendLine($"Rapor: {niyet.Tur}, {(niyet.Tur == RaporTuru.KritikStok ? "şu anki stok" : aralik)}");
        foreach (var satir in hesap.Satirlar)
            sb.AppendLine($"{satir.Baslik}: {satir.Deger}");
        if (hesap.Satirlar.Count == 0)
            sb.AppendLine("Kayıt yok.");
        hesap.Metin = sb.ToString();
        return hesap;
    }

    private void EnCokSatanHesapla(RaporHesabi hesap, RaporNiyeti niyet, string aralik)
    {
        List<UrunSatisi> urunler = _servis.EnCokSatanlar(hesap.Baslangic, hesap.Bitis, niyet.Limit);
        for (int i = 0; i < urunler.Count; i++)
            Ekle(hesap, $"{i + 1}. {urunler[i].UrunAdi}", $"{urunler[i].Adet} adet, {Para(urunler[i].Tutar)}");

        if (urunler.Count == 0)
        {
            hesap.Sablon = $"{aralik} satış yok.";
            return;
        }

        hesap.Sablon = $"{aralik} en çok satan ürün: {urunler[0].UrunAdi} ({urunler[0].Adet} adet).";
        if (urunler.Count > 1)
            hesap.Sablon += $" Ardından {urunler[1].UrunAdi} ({urunler[1].Adet} adet) geliyor.";
    }

    private void CiroHesapla(RaporHesabi hesap, RaporNiyeti niyet, string aralik)
    {
        decimal toplam = _servis.Ciro(hesap.Baslangic, hesap.Bitis);
        int siparis = _servis.KapananSiparisSayisi(hesap.Baslangic, hesap.Bitis);
        Dictionary<DateTime, decimal> gunler = _servis.GunlukCirolar(hesap.Baslangic, hesap.Bitis);

        Ekle(hesap, "Toplam ciro", Para(toplam));
        Ekle(hesap, "Kapanan sipariş", siparis.ToString(Turkce));
        // Günlük satırlar yeniden eskiye; "dün" sorusunda dünün cirosu ayrıca ve adıyla görünür.
        // Bir haftadan uzun aralıkta satış olmayan günler listeyi uzatmasın diye yazılmaz.
        if (niyet.GunSayisi > 1)
        {
            foreach (var gun in gunler.OrderByDescending(g => g.Key))
            {
                if (niyet.GunSayisi > 7 && gun.Value == 0)
                    continue;
                Ekle(hesap, GunAdi(gun.Key, hesap.Bitis), Para(gun.Value));
            }
        }

        hesap.Sablon = $"{aralik} toplam ciro {Para(toplam)}, kapanan sipariş {siparis}.";
        if (niyet.GunSayisi == 2)
        {
            hesap.Sablon += $" Dün {Para(gunler[hesap.Baslangic])}, bugün {Para(gunler[hesap.Bitis])}.";
        }
        else if (niyet.GunSayisi > 2 && toplam > 0)
        {
            var enYuksek = gunler.OrderByDescending(g => g.Value).ThenByDescending(g => g.Key).First();
            hesap.Sablon += $" En yüksek gün {enYuksek.Key.ToString("dd.MM.yyyy", Turkce)} ({Para(enYuksek.Value)}).";
        }
    }

    private void YogunlukHesapla(RaporHesabi hesap, RaporNiyeti niyet, string aralik)
    {
        List<SaatlikYogunluk> saatler = _servis.SaatlikYogunluklar(hesap.Baslangic, hesap.Bitis)
            .OrderByDescending(y => y.SiparisSayisi)
            .ThenBy(y => y.Saat)
            .Take(niyet.Limit)
            .ToList();

        foreach (var y in saatler)
            Ekle(hesap, SaatAraligi(y.Saat), $"{y.SiparisSayisi} sipariş");

        hesap.Sablon = saatler.Count == 0
            ? $"{aralik} sipariş yok."
            : $"{aralik} en yoğun saat {SaatAraligi(saatler[0].Saat)} ({saatler[0].SiparisSayisi} sipariş).";
    }

    private void PersonelHesapla(RaporHesabi hesap, RaporNiyeti niyet, string aralik)
    {
        List<PersonelSatisi> personeller = _servis.PersonelSatislari(hesap.Baslangic, hesap.Bitis)
            .Take(niyet.Limit)
            .ToList();

        foreach (var p in personeller)
            Ekle(hesap, p.PersonelAdi, $"{p.SiparisSayisi} sipariş, {Para(p.Ciro)}");

        hesap.Sablon = personeller.Count == 0
            ? $"{aralik} kapanan sipariş yok."
            : $"{aralik} en çok satış yapan personel: {personeller[0].PersonelAdi} " +
              $"({personeller[0].SiparisSayisi} sipariş, {Para(personeller[0].Ciro)}).";
    }

    private void FireHesapla(RaporHesabi hesap, RaporNiyeti niyet, string aralik)
    {
        List<FireOzeti> tumu = _servis.FireRaporu(hesap.Baslangic, hesap.Bitis);
        foreach (var f in tumu.Take(niyet.Limit))
            Ekle(hesap, f.MalzemeAdi, $"{Miktar(f.Miktar)} {f.Birim} ({f.KayitSayisi} kayıt)");

        hesap.Sablon = tumu.Count == 0
            ? $"{aralik} fire kaydı yok."
            : $"{aralik} en çok fire: {tumu[0].MalzemeAdi} ({Miktar(tumu[0].Miktar)} {tumu[0].Birim}). " +
              $"Toplam {tumu.Count} malzemede fire var.";
    }

    private void KritikStokHesapla(RaporHesabi hesap, RaporNiyeti niyet)
    {
        // Kritik stok anlık bir durumdur, gün sayısı kullanılmaz.
        List<Malzeme> tumu = _servis.KritikStoklar();
        foreach (var m in tumu.Take(niyet.Limit))
            Ekle(hesap, m.Ad, $"{Miktar(m.StokMiktari)} {m.Birim} (kritik seviye {Miktar(m.KritikSeviye)})");

        hesap.Sablon = tumu.Count == 0
            ? "Şu anda kritik seviyede malzeme yok."
            : $"Şu anda kritik seviyede {tumu.Count} malzeme var: " +
              string.Join(", ", tumu.Take(3).Select(m => $"{m.Ad} ({Miktar(m.StokMiktari)} {m.Birim})")) + ".";
    }

    private static void Ekle(RaporHesabi hesap, string baslik, string deger) =>
        hesap.Satirlar.Add(new RaporAsistaniSatiri { Baslik = baslik, Deger = deger });

    private static string Para(decimal tutar) => tutar.ToString("N2", Turkce) + " ₺";

    private static string Miktar(decimal miktar) => miktar.ToString("0.##", Turkce);

    /// <summary>"Bugün, 30.11.2026 Pazartesi" ya da "Dün, 29.11.2026 Pazar" gibi gün yazısı.</summary>
    private static string GunAdi(DateTime gun, DateTime bugun)
    {
        string tarih = gun.ToString("dd.MM.yyyy dddd", Turkce);
        if (gun == bugun)
            return "Bugün, " + tarih;
        if (gun == bugun.AddDays(-1))
            return "Dün, " + tarih;
        return tarih;
    }

    private static string SaatAraligi(int saat) => $"{saat:00}:00-{saat + 1:00}:00";
}
