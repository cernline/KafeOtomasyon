using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Business.Raporlar;

/// <summary>
/// Rapor hesapları. Bütün metotlar tarih aralığı alır; aralık gün olarak
/// düşünülür, yani başlangıç gününün 00:00'ından bitiş gününün sonuna kadar.
/// Ciro hesaplarında yalnızca Kapandi siparişler sayılır ve Kapanis tarihine
/// bakılır; iptal edilen ve hâlâ açık olan siparişler ciroya girmez.
/// </summary>
public class RaporServisi
{
    private readonly CafeDbContext _context;
    private readonly StokServisi _stokServisi;

    public RaporServisi(CafeDbContext context)
    {
        _context = context;
        _stokServisi = new StokServisi(context);
    }

    /// <summary>Tek bir günün cirosu.</summary>
    public decimal GunlukCiro(DateTime gun)
    {
        return Ciro(gun, gun);
    }

    /// <summary>Tarih aralığındaki toplam ciro.</summary>
    public decimal Ciro(DateTime baslangic, DateTime bitis)
    {
        // SQLite decimal toplayamadığı için siparişler önce belleğe alınıyor.
        return KapananSiparisler(baslangic, bitis).Sum(s => s.Toplam);
    }

    /// <summary>Aralıkta kapanan (ödemesi tamamlanan) sipariş sayısı.</summary>
    public int KapananSiparisSayisi(DateTime baslangic, DateTime bitis)
    {
        return DurumaGoreSay(SiparisDurumu.Kapandi, baslangic, bitis);
    }

    /// <summary>
    /// Aralıkta iptal edilen sipariş sayısı. İptal edilince Kapanis alanı
    /// dolduğu için iptal tarihi olarak Kapanis kullanılır.
    /// </summary>
    public int IptalSayisi(DateTime baslangic, DateTime bitis)
    {
        return DurumaGoreSay(SiparisDurumu.Iptal, baslangic, bitis);
    }

    /// <summary>
    /// Aralıktaki her günün cirosu. Satış olmayan günler de 0 ile listede yer alır.
    /// </summary>
    public Dictionary<DateTime, decimal> GunlukCirolar(DateTime baslangic, DateTime bitis)
    {
        var sonuc = new Dictionary<DateTime, decimal>();
        for (DateTime gun = baslangic.Date; gun <= bitis.Date; gun = gun.AddDays(1))
        {
            sonuc[gun] = 0;
        }

        foreach (Siparis siparis in KapananSiparisler(baslangic, bitis))
        {
            sonuc[siparis.Kapanis!.Value.Date] += siparis.Toplam;
        }

        return sonuc;
    }

    /// <summary>
    /// En çok satan ürünler. Önce adede, adet eşitse tutara göre sıralanır.
    /// Tutar, indirim uygulanmadan önceki kalem tutarıdır.
    /// </summary>
    public List<UrunSatisi> EnCokSatanlar(DateTime baslangic, DateTime bitis, int limit = 5)
    {
        if (limit <= 0)
            throw new ArgumentOutOfRangeException(nameof(limit), "Limit sıfırdan büyük olmalı.");

        List<SiparisKalemi> kalemler = KapananSiparisler(baslangic, bitis)
            .SelectMany(s => s.Kalemler)
            .ToList();

        return kalemler
            .GroupBy(k => k.UrunId)
            .Select(g => new UrunSatisi
            {
                UrunId = g.Key,
                UrunAdi = g.First().Urun!.Ad,
                Adet = g.Sum(k => k.Adet),
                Tutar = g.Sum(k => k.Tutar)
            })
            .OrderByDescending(u => u.Adet)
            .ThenByDescending(u => u.Tutar)
            .ThenBy(u => u.UrunAdi)
            .Take(limit)
            .ToList();
    }

    /// <summary>
    /// Saat bazlı yoğunluk: aralıkta açılan siparişler Acilis saatine göre sayılır.
    /// İptal edilen siparişler sayılmaz. Yalnızca sipariş olan saatler döner.
    /// </summary>
    public List<SaatlikYogunluk> SaatlikYogunluklar(DateTime baslangic, DateTime bitis)
    {
        AraligiKontrolEt(baslangic, bitis);
        DateTime ilk = baslangic.Date;
        DateTime son = bitis.Date.AddDays(1);

        List<DateTime> acilislar = _context.Siparisler
            .Where(s => s.Durum != SiparisDurumu.Iptal && s.Acilis >= ilk && s.Acilis < son)
            .Select(s => s.Acilis)
            .ToList();

        return acilislar
            .GroupBy(a => a.Hour)
            .Select(g => new SaatlikYogunluk { Saat = g.Key, SiparisSayisi = g.Count() })
            .OrderBy(y => y.Saat)
            .ToList();
    }

    /// <summary>Her personelin aralıkta kapattığı sipariş sayısı ve cirosu, çoktan aza.</summary>
    public List<PersonelSatisi> PersonelSatislari(DateTime baslangic, DateTime bitis)
    {
        return KapananSiparisler(baslangic, bitis)
            .GroupBy(s => s.PersonelId)
            .Select(g => new PersonelSatisi
            {
                PersonelId = g.Key,
                PersonelAdi = g.First().Personel!.Ad,
                SiparisSayisi = g.Count(),
                Ciro = g.Sum(s => s.Toplam)
            })
            .OrderByDescending(p => p.Ciro)
            .ThenBy(p => p.PersonelAdi)
            .ToList();
    }

    /// <summary>Malzeme bazında fire toplamları (yalnızca Fire tipli hareketler).</summary>
    public List<FireOzeti> FireRaporu(DateTime baslangic, DateTime bitis)
    {
        AraligiKontrolEt(baslangic, bitis);
        DateTime ilk = baslangic.Date;
        DateTime son = bitis.Date.AddDays(1);

        List<StokHareketi> fireler = _context.StokHareketleri
            .Include(h => h.Malzeme)
            .Where(h => h.Tip == StokHareketTipi.Fire && h.Tarih >= ilk && h.Tarih < son)
            .ToList();

        return fireler
            .GroupBy(h => h.MalzemeId)
            .Select(g => new FireOzeti
            {
                MalzemeId = g.Key,
                MalzemeAdi = g.First().Malzeme!.Ad,
                Birim = g.First().Malzeme!.Birim,
                // Fire hareketi stoktan düştüğü için eksi yazılır; raporda artı gösterilir.
                Miktar = -g.Sum(h => h.Miktar),
                KayitSayisi = g.Count()
            })
            .OrderByDescending(f => f.Miktar)
            .ToList();
    }

    /// <summary>Tek bir günün fire raporu.</summary>
    public List<FireOzeti> GunlukFire(DateTime gun)
    {
        return FireRaporu(gun, gun);
    }

    /// <summary>Stoğu kritik seviyede ya da altında olan aktif malzemeler.</summary>
    public List<Malzeme> KritikStoklar()
    {
        return _stokServisi.KritikStoklar();
    }

    /// <summary>
    /// Aralıkta kapanan siparişlerin ödemelerinin yönteme göre dağılımı.
    /// Toplamı aynı aralığın cirosuna eşittir.
    /// </summary>
    public List<OdemeDagilimi> OdemeDagilimlari(DateTime baslangic, DateTime bitis)
    {
        return KapananSiparisler(baslangic, bitis)
            .SelectMany(s => s.Odemeler)
            .GroupBy(o => o.Yontem)
            .Select(g => new OdemeDagilimi
            {
                Yontem = g.Key,
                OdemeSayisi = g.Count(),
                Tutar = g.Sum(o => o.Tutar)
            })
            .OrderBy(d => d.Yontem)
            .ToList();
    }

    /// <summary>
    /// Bir günün kapanış raporu. Her bölüm bu sınıftaki ilgili metottan gelir,
    /// böylece ekrandaki rakamlarla rapordaki rakamlar aynı kuralla hesaplanır.
    /// </summary>
    public GunSonuOzeti GunSonu(DateTime gun)
    {
        return new GunSonuOzeti
        {
            Gun = gun.Date,
            KapananSiparisSayisi = KapananSiparisSayisi(gun, gun),
            IptalSayisi = IptalSayisi(gun, gun),
            Ciro = GunlukCiro(gun),
            OdemeDagilimlari = OdemeDagilimlari(gun, gun),
            EnCokSatanlar = EnCokSatanlar(gun, gun, 5),
            Fireler = GunlukFire(gun),
            KritikStoklar = KritikStoklar()
        };
    }

    /// <summary>
    /// Aralıkta kapanmış siparişleri kalemleri, ödemeleri ve personeliyle getirir.
    /// Tarih filtresi veritabanında, tutar hesapları bellekte yapılır.
    /// </summary>
    private List<Siparis> KapananSiparisler(DateTime baslangic, DateTime bitis)
    {
        AraligiKontrolEt(baslangic, bitis);
        DateTime ilk = baslangic.Date;
        DateTime son = bitis.Date.AddDays(1);

        return _context.Siparisler
            .Include(s => s.Kalemler).ThenInclude(k => k.Urun)
            .Include(s => s.Odemeler)
            .Include(s => s.Personel)
            .Where(s => s.Durum == SiparisDurumu.Kapandi
                     && s.Kapanis != null
                     && s.Kapanis >= ilk
                     && s.Kapanis < son)
            .ToList();
    }

    /// <summary>Verilen durumdaki siparişleri Kapanis tarihine göre sayar.</summary>
    private int DurumaGoreSay(SiparisDurumu durum, DateTime baslangic, DateTime bitis)
    {
        AraligiKontrolEt(baslangic, bitis);
        DateTime ilk = baslangic.Date;
        DateTime son = bitis.Date.AddDays(1);

        return _context.Siparisler.Count(s => s.Durum == durum
                                           && s.Kapanis != null
                                           && s.Kapanis >= ilk
                                           && s.Kapanis < son);
    }

    private static void AraligiKontrolEt(DateTime baslangic, DateTime bitis)
    {
        if (bitis.Date < baslangic.Date)
            throw new ArgumentException("Bitiş tarihi başlangıç tarihinden önce olamaz.", nameof(bitis));
    }
}
