using Cafe.Business;
using Cafe.Business.Odemeler;
using Cafe.Business.Raporlar;
using Cafe.Models.Entities;
using Cafe.Models.Enums;

namespace Cafe.Tests;

public class RaporServisiTests : IDisposable
{
    private readonly TestVeritabani _db;
    private readonly SiparisServisi _siparisServisi;
    private readonly RaporServisi _rapor;

    // Happy hour (15-17) dışında kalan saatler kullanılıyor ki tutarlar kolay hesaplansın.
    private static readonly DateTime Gun = new DateTime(2026, 11, 20);
    private DateTime _saat = Gun.AddHours(10);

    public RaporServisiTests()
    {
        _db = new TestVeritabani(seedYukle: true);
        _siparisServisi = new SiparisServisi(_db.Context, new KafeAyarlari(), () => _saat);
        _rapor = new RaporServisi(_db.Context);
    }

    public void Dispose() => _db.Dispose();

    // ---- Ciro ----

    [Fact]
    public void GunlukCiro_Kapanan_Siparislerin_Toplamidir()
    {
        Satis(1, "Latte", 2, Gun.AddHours(10));   // 240
        Satis(2, "Çay", 3, Gun.AddHours(11));     // 120

        Assert.Equal(360, _rapor.GunlukCiro(Gun));
    }

    [Fact]
    public void Iptal_Edilen_Siparis_Ciroya_Girmez()
    {
        Satis(1, "Latte", 1, Gun.AddHours(10));   // 120

        _saat = Gun.AddHours(12);
        Siparis iptal = _siparisServisi.SiparisAc(MasaId(2), PersonelId(0));
        _siparisServisi.KalemEkle(iptal.Id, UrunId("Cheesecake"), 2);
        _siparisServisi.IptalEt(iptal.Id);

        Assert.Equal(120, _rapor.GunlukCiro(Gun));
        Assert.DoesNotContain(_rapor.EnCokSatanlar(Gun, Gun), u => u.UrunAdi == "Cheesecake");
    }

    [Fact]
    public void Acik_Ve_Kismi_Odenmis_Siparis_Ciroya_Girmez()
    {
        Satis(1, "Latte", 1, Gun.AddHours(10));   // 120

        _saat = Gun.AddHours(11);
        Siparis acik = _siparisServisi.SiparisAc(MasaId(2), PersonelId(0));
        _siparisServisi.KalemEkle(acik.Id, UrunId("Brownie"), 1);

        Siparis kismi = _siparisServisi.SiparisAc(MasaId(3), PersonelId(0));
        _siparisServisi.KalemEkle(kismi.Id, UrunId("Brownie"), 2);           // 300
        _siparisServisi.OdemeAl(kismi.Id, new NakitOdeme(), 100);            // 200 kaldı

        Assert.Equal(120, _rapor.GunlukCiro(Gun));
        // Kapanmamış siparişin 100 TL'lik ödemesi de dağılıma girmez.
        Assert.Equal(120, _rapor.OdemeDagilimlari(Gun, Gun).Sum(d => d.Tutar));
    }

    [Fact]
    public void Ciro_Kapanis_Tarihine_Gore_Sayilir()
    {
        // 23:30'da açılıp ertesi gün 00:30'da kapanan sipariş ertesi günün cirosudur.
        _saat = Gun.AddHours(23).AddMinutes(30);
        Siparis siparis = _siparisServisi.SiparisAc(MasaId(1), PersonelId(0));
        _siparisServisi.KalemEkle(siparis.Id, UrunId("Çay"), 2);   // 80

        _saat = Gun.AddDays(1).AddMinutes(30);
        _siparisServisi.OdemeAl(siparis.Id, new NakitOdeme(), 80);

        Assert.Equal(0, _rapor.GunlukCiro(Gun));
        Assert.Equal(80, _rapor.GunlukCiro(Gun.AddDays(1)));
    }

    [Fact]
    public void Ciro_Tarih_Araligindaki_Gunleri_Toplar()
    {
        Satis(1, "Latte", 1, Gun.AddHours(10));              // 120
        Satis(1, "Çay", 1, Gun.AddDays(1).AddHours(10));     // 40
        Satis(1, "Su", 1, Gun.AddDays(3).AddHours(10));      // 25, aralık dışında

        Assert.Equal(160, _rapor.Ciro(Gun, Gun.AddDays(2)));
    }

    [Fact]
    public void GunlukCirolar_Satis_Olmayan_Gunu_Sifir_Gosterir()
    {
        Satis(1, "Latte", 1, Gun.AddHours(10));              // 120
        Satis(1, "Çay", 1, Gun.AddDays(2).AddHours(10));     // 40

        Dictionary<DateTime, decimal> cirolar = _rapor.GunlukCirolar(Gun, Gun.AddDays(2));

        Assert.Equal(3, cirolar.Count);
        Assert.Equal(120, cirolar[Gun]);
        Assert.Equal(0, cirolar[Gun.AddDays(1)]);
        Assert.Equal(40, cirolar[Gun.AddDays(2)]);
    }

    [Fact]
    public void Siparis_Ve_Iptal_Sayilari_Ayri_Sayilir()
    {
        Satis(1, "Latte", 1, Gun.AddHours(10));
        Satis(2, "Çay", 1, Gun.AddHours(11));
        Satis(1, "Su", 1, Gun.AddDays(1).AddHours(10));    // aralık dışında

        _saat = Gun.AddHours(12);
        Siparis iptal = _siparisServisi.SiparisAc(MasaId(3), PersonelId(0));
        _siparisServisi.KalemEkle(iptal.Id, UrunId("Brownie"), 1);
        _siparisServisi.IptalEt(iptal.Id);

        Siparis acik = _siparisServisi.SiparisAc(MasaId(4), PersonelId(0));
        _siparisServisi.KalemEkle(acik.Id, UrunId("Çay"), 1);   // açık sipariş sayılmaz

        Assert.Equal(2, _rapor.KapananSiparisSayisi(Gun, Gun));
        Assert.Equal(1, _rapor.IptalSayisi(Gun, Gun));
        Assert.Equal(3, _rapor.KapananSiparisSayisi(Gun, Gun.AddDays(1)));
    }

    [Fact]
    public void Bitis_Baslangictan_Once_Olamaz()
    {
        Assert.Throws<ArgumentException>(() => _rapor.Ciro(Gun, Gun.AddDays(-1)));
    }

    // ---- En çok satanlar ----

    [Fact]
    public void EnCokSatanlar_Adete_Gore_Siralanir_Ve_Limit_Uygulanir()
    {
        Satis(1, "Çay", 5, Gun.AddHours(10));
        Satis(2, "Latte", 2, Gun.AddHours(11));
        Satis(3, "Çay", 1, Gun.AddHours(12));
        Satis(4, "Brownie", 1, Gun.AddHours(13));

        List<UrunSatisi> liste = _rapor.EnCokSatanlar(Gun, Gun, limit: 2);

        Assert.Equal(2, liste.Count);
        Assert.Equal("Çay", liste[0].UrunAdi);
        Assert.Equal(6, liste[0].Adet);
        Assert.Equal(240, liste[0].Tutar);
        Assert.Equal("Latte", liste[1].UrunAdi);
    }

    [Fact]
    public void EnCokSatanlar_Limit_Sifir_Olamaz()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _rapor.EnCokSatanlar(Gun, Gun, limit: 0));
    }

    // ---- Saatlik yoğunluk ----

    [Fact]
    public void SaatlikYogunluk_Acilis_Saatine_Gore_Sayar()
    {
        Satis(1, "Çay", 1, Gun.AddHours(10));
        Satis(2, "Çay", 1, Gun.AddHours(10).AddMinutes(45));
        Satis(3, "Çay", 1, Gun.AddHours(13));

        // Açık sipariş de yoğunluğa sayılır.
        _saat = Gun.AddHours(13).AddMinutes(20);
        _siparisServisi.SiparisAc(MasaId(4), PersonelId(0));

        // İptal edilen sipariş sayılmaz.
        _saat = Gun.AddHours(14);
        Siparis iptal = _siparisServisi.SiparisAc(MasaId(5), PersonelId(0));
        _siparisServisi.IptalEt(iptal.Id);

        List<SaatlikYogunluk> liste = _rapor.SaatlikYogunluklar(Gun, Gun);

        Assert.Equal(2, liste.Count);
        Assert.Equal(10, liste[0].Saat);
        Assert.Equal(2, liste[0].SiparisSayisi);
        Assert.Equal(13, liste[1].Saat);
        Assert.Equal(2, liste[1].SiparisSayisi);
    }

    // ---- Personel ----

    [Fact]
    public void PersonelSatislari_Her_Personelin_Cirosunu_Ayri_Toplar()
    {
        Satis(1, "Latte", 1, Gun.AddHours(10), personelSirasi: 0);   // 120
        Satis(2, "Latte", 1, Gun.AddHours(11), personelSirasi: 0);   // 120
        Satis(3, "Çay", 1, Gun.AddHours(12), personelSirasi: 1);     // 40

        List<PersonelSatisi> liste = _rapor.PersonelSatislari(Gun, Gun);

        Assert.Equal(2, liste.Count);
        Assert.Equal(PersonelId(0), liste[0].PersonelId);
        Assert.Equal(2, liste[0].SiparisSayisi);
        Assert.Equal(240, liste[0].Ciro);
        Assert.Equal(40, liste[1].Ciro);
    }

    // ---- Fire ----

    [Fact]
    public void GunlukFire_Yalnizca_O_Gunun_Fire_Hareketlerini_Toplar()
    {
        var stok = new StokServisi(_db.Context);
        Malzeme sut = Malzeme("Süt");

        stok.FireKaydet(sut.Id, 200, "Döküldü");
        stok.FireKaydet(sut.Id, 50, "Bozuldu");
        stok.FireKaydet(sut.Id, 30, "Başka gün");
        stok.StokGirisi(sut.Id, 1000);   // fire değil, sayılmamalı

        // FireKaydet şimdiki zamanı yazar; testte hareketleri istenen güne taşıyoruz.
        foreach (StokHareketi h in _db.Context.StokHareketleri.Where(h => h.MalzemeId == sut.Id).ToList())
        {
            h.Tarih = h.Aciklama == "Başka gün" ? Gun.AddDays(-1).AddHours(9) : Gun.AddHours(9);
        }
        _db.Context.SaveChanges();

        List<FireOzeti> liste = _rapor.GunlukFire(Gun);

        FireOzeti ozet = Assert.Single(liste);
        Assert.Equal("Süt", ozet.MalzemeAdi);
        Assert.Equal(250, ozet.Miktar);
        Assert.Equal(2, ozet.KayitSayisi);
    }

    // ---- Kritik stok ----

    [Fact]
    public void KritikStoklar_Kritik_Seviyedeki_Malzemeyi_Listeler()
    {
        var stok = new StokServisi(_db.Context);
        Malzeme sut = Malzeme("Süt");
        Assert.DoesNotContain(_rapor.KritikStoklar(), m => m.Id == sut.Id);

        stok.SayimDuzelt(sut.Id, sut.KritikSeviye);

        Assert.Contains(_rapor.KritikStoklar(), m => m.Id == sut.Id);
    }

    // ---- Ödeme yöntemi ----

    [Fact]
    public void OdemeDagilimi_Yonteme_Gore_Toplar_Ve_Ciroya_Esittir()
    {
        Satis(1, "Latte", 1, Gun.AddHours(10), new NakitOdeme());   // 120
        Satis(2, "Çay", 2, Gun.AddHours(11), new NakitOdeme());     // 80
        Satis(3, "Brownie", 1, Gun.AddHours(12), new KartOdeme());  // 150

        // Bir sipariş iki ödemeyle kapanıyor: 50 kart + 90 nakit.
        _saat = Gun.AddHours(13);
        Siparis bolunmus = _siparisServisi.SiparisAc(MasaId(4), PersonelId(0));
        _siparisServisi.KalemEkle(bolunmus.Id, UrunId("Kaşarlı Tost"), 1);   // 140
        _siparisServisi.OdemeAl(bolunmus.Id, new KartOdeme(), 50);
        _siparisServisi.OdemeAl(bolunmus.Id, new NakitOdeme(), 100);       // 10 para üstü

        List<OdemeDagilimi> liste = _rapor.OdemeDagilimlari(Gun, Gun);

        OdemeDagilimi nakit = liste.Single(d => d.Yontem == OdemeYontemi.Nakit);
        OdemeDagilimi kart = liste.Single(d => d.Yontem == OdemeYontemi.Kart);
        Assert.Equal(3, nakit.OdemeSayisi);
        Assert.Equal(290, nakit.Tutar);
        Assert.Equal(2, kart.OdemeSayisi);
        Assert.Equal(200, kart.Tutar);
        Assert.Equal(_rapor.GunlukCiro(Gun), liste.Sum(d => d.Tutar));
    }

    // ---- Gün sonu ----

    [Fact]
    public void GunSonu_Ciroyu_Iptaller_Haric_Ve_Diger_Metotlarla_Ayni_Hesaplar()
    {
        Satis(1, "Latte", 2, Gun.AddHours(10), new NakitOdeme());   // 240
        Satis(2, "Brownie", 1, Gun.AddHours(11), new KartOdeme());  // 150
        Satis(3, "Çay", 1, Gun.AddDays(1).AddHours(10));            // ertesi gün, girmez

        _saat = Gun.AddHours(12);
        Siparis iptal = _siparisServisi.SiparisAc(MasaId(4), PersonelId(0));
        _siparisServisi.KalemEkle(iptal.Id, UrunId("Cheesecake"), 3);
        _siparisServisi.IptalEt(iptal.Id);

        GunSonuOzeti ozet = _rapor.GunSonu(Gun.AddHours(15));

        Assert.Equal(Gun, ozet.Gun);
        Assert.Equal(390, ozet.Ciro);
        Assert.Equal(_rapor.GunlukCiro(Gun), ozet.Ciro);
        Assert.Equal(2, ozet.KapananSiparisSayisi);
        Assert.Equal(1, ozet.IptalSayisi);
        Assert.Equal(ozet.Ciro, ozet.OdemeDagilimlari.Sum(d => d.Tutar));
        Assert.Equal(240, ozet.OdemeDagilimlari.Single(d => d.Yontem == OdemeYontemi.Nakit).Tutar);
        Assert.Equal(150, ozet.OdemeDagilimlari.Single(d => d.Yontem == OdemeYontemi.Kart).Tutar);
        Assert.Equal("Latte", ozet.EnCokSatanlar.First().UrunAdi);
        Assert.DoesNotContain(ozet.EnCokSatanlar, u => u.UrunAdi == "Cheesecake");
    }

    [Fact]
    public void GunSonu_Satis_Olmayan_Gunde_Sifir_Ve_Bos_Listeler_Doner()
    {
        GunSonuOzeti ozet = _rapor.GunSonu(Gun);

        Assert.Equal(0, ozet.Ciro);
        Assert.Equal(0, ozet.KapananSiparisSayisi);
        Assert.Equal(0, ozet.IptalSayisi);
        Assert.Empty(ozet.OdemeDagilimlari);
        Assert.Empty(ozet.EnCokSatanlar);
        Assert.Empty(ozet.Fireler);
    }

    // ---- Yardımcılar ----

    /// <summary>Verilen saatte sipariş açar, tek kalem ekler ve tam ödemeyle kapatır.</summary>
    private Siparis Satis(int masaNo, string urun, int adet, DateTime saat,
                          IOdemeYontemi? odeme = null, int personelSirasi = 0)
    {
        _saat = saat;
        Siparis siparis = _siparisServisi.SiparisAc(MasaId(masaNo), PersonelId(personelSirasi));
        _siparisServisi.KalemEkle(siparis.Id, UrunId(urun), adet);
        _siparisServisi.OdemeAl(siparis.Id, odeme ?? new NakitOdeme(), siparis.Toplam);
        return siparis;
    }

    private int MasaId(int no) => _db.Context.Masalar.First(m => m.No == no).Id;

    private int PersonelId(int sira) => _db.Context.Personeller.OrderBy(p => p.Id).Skip(sira).First().Id;

    private int UrunId(string ad) => _db.Context.Urunler.First(u => u.Ad == ad).Id;

    private Malzeme Malzeme(string ad) => _db.Context.Malzemeler.First(m => m.Ad == ad);
}
