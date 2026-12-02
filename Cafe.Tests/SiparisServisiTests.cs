using Cafe.Business;
using Cafe.Business.Odemeler;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

public class SiparisServisiTests : IDisposable
{
    private readonly TestVeritabani _db;
    private readonly SiparisServisi _servis;
    private DateTime _saat = new DateTime(2026, 11, 19, 10, 0, 0);   // happy hour dışında

    private readonly int _masaId;
    private readonly int _personelId;

    public SiparisServisiTests()
    {
        _db = new TestVeritabani(seedYukle: true);
        _servis = new SiparisServisi(_db.Context, new KafeAyarlari(), () => _saat);
        _masaId = _db.Context.Masalar.First(m => m.No == 3).Id;
        _personelId = _db.Context.Personeller.First().Id;
    }

    public void Dispose() => _db.Dispose();

    // ---- Masa ve sipariş açma ----

    [Fact]
    public void SiparisAc_Masayi_Dolu_Yapar()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);

        Assert.Equal(SiparisDurumu.Acik, siparis.Durum);
        Assert.Equal(MasaDurumu.Dolu, Masa().Durum);
    }

    [Fact]
    public void Ayni_Masada_Ikinci_Acik_Siparis_Acilamaz()
    {
        _servis.SiparisAc(_masaId, _personelId);

        Assert.Throws<InvalidOperationException>(() => _servis.SiparisAc(_masaId, _personelId));
    }

    [Fact]
    public void Siparis_Kapaninca_Ayni_Masada_Yeni_Siparis_Acilabilir()
    {
        Siparis ilk = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(ilk.Id, UrunId("Çay"), 1);
        _servis.OdemeAl(ilk.Id, new NakitOdeme(), 40);

        Siparis ikinci = _servis.SiparisAc(_masaId, _personelId);

        Assert.NotEqual(ilk.Id, ikinci.Id);
    }

    // ---- Kalem ve stok ----

    [Fact]
    public void KalemEkle_Stogu_Receteye_Gore_Duser()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);

        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);

        // Latte: 200 ml süt, 18 g kahve
        Assert.Equal(1200 - 400, Malzeme("Süt").StokMiktari);
        Assert.Equal(2000 - 36, Malzeme("Kahve Çekirdeği").StokMiktari);
        Assert.True(Malzeme("Süt").KritikMi);
    }

    [Fact]
    public void KalemEkle_Fiyati_Kopyalar_Ve_Toplami_Hesaplar()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);

        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);
        _servis.KalemEkle(siparis.Id, UrunId("Cheesecake"), 1);

        Assert.Equal(2 * 120 + 160, siparis.Toplam);
        Assert.All(siparis.Kalemler, k => Assert.True(k.BirimFiyat > 0));
    }

    [Fact]
    public void Yetersiz_Stokta_Kalem_Eklenemez_Ve_Hicbir_Sey_Degismez()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);

        // Stokta 12 dilim cheesecake var.
        Assert.Throws<YetersizStokException>(() => _servis.KalemEkle(siparis.Id, UrunId("Cheesecake"), 13));

        Assert.Empty(siparis.Kalemler);
        Assert.Equal(12, Malzeme("Cheesecake Dilimi").StokMiktari);
        Assert.Equal(0, siparis.Toplam);
    }

    [Fact]
    public void Recetesi_Olmayan_Urun_Stok_Kontrolu_Olmadan_Satilir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        int hareketSayisi = _db.Context.StokHareketleri.Count();

        _servis.KalemEkle(siparis.Id, UrunId("Su"), 50);

        Assert.Equal(hareketSayisi, _db.Context.StokHareketleri.Count());
        Assert.Equal(50 * 25, siparis.Toplam);
    }

    [Fact]
    public void KalemCikar_Stogu_Geri_Alir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        SiparisKalemi kalem = _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);

        _servis.KalemCikar(siparis.Id, kalem.Id);

        Assert.Equal(1200, Malzeme("Süt").StokMiktari);
        Assert.Empty(siparis.Kalemler);
        Assert.Equal(0, siparis.Toplam);
        Assert.Contains(_db.Context.StokHareketleri.ToList(), h => h.Tip == StokHareketTipi.Iptal);
    }

    [Fact]
    public void Pasif_Urun_Siparise_Eklenemez()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        Urun cay = _db.Context.Urunler.First(u => u.Ad == "Çay");
        cay.Aktif = false;
        _db.Context.SaveChanges();

        Assert.Throws<InvalidOperationException>(() => _servis.KalemEkle(siparis.Id, cay.Id, 1));
    }

    [Fact]
    public void Ilk_Urun_Eklenemezse_Siparis_Acilmaz_Ve_Masa_Bos_Kalir()
    {
        // Stok 1000 Latte'ye yetmez; sipariş açılıp boş kalmamalı.
        Assert.Throws<YetersizStokException>(
            () => _servis.SiparisAcVeKalemEkle(_masaId, _personelId, null, UrunId("Latte"), 1000));

        _db.Context.ChangeTracker.Clear();
        Assert.Empty(_db.Context.Siparisler.Where(s => s.MasaId == _masaId));
        Assert.Equal(MasaDurumu.Bos, _db.Context.Masalar.Find(_masaId)!.Durum);
        Assert.Null(_servis.AcikSiparisGetir(_masaId));
    }

    [Fact]
    public void Siparis_Ilk_Urunle_Birlikte_Acilir()
    {
        Siparis siparis = _servis.SiparisAcVeKalemEkle(_masaId, _personelId, null, UrunId("Americano"), 2);

        _db.Context.ChangeTracker.Clear();
        Siparis kayitli = _servis.AcikSiparisGetir(_masaId)!;
        Assert.Equal(siparis.Id, kayitli.Id);
        Assert.Equal(2, Assert.Single(kayitli.Kalemler).Adet);
        Assert.Equal(200, kayitli.Toplam);
        Assert.Equal(MasaDurumu.Dolu, kayitli.Masa!.Durum);
    }

    // ---- İptal ----

    [Fact]
    public void IptalEt_Stogu_Geri_Alir_Ve_Masayi_Bosaltir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);
        _servis.KalemEkle(siparis.Id, UrunId("Cheesecake"), 1);

        _servis.IptalEt(siparis.Id);

        Assert.Equal(SiparisDurumu.Iptal, siparis.Durum);
        Assert.Equal(MasaDurumu.Bos, Masa().Durum);
        Assert.Equal(1200, Malzeme("Süt").StokMiktari);
        Assert.Equal(12, Malzeme("Cheesecake Dilimi").StokMiktari);
        // Sipariş silinmez, kayıt olarak durur.
        Assert.True(_db.Context.Siparisler.Any(s => s.Id == siparis.Id));
    }

    [Fact]
    public void Iptal_Edilmis_Siparis_Ikinci_Kez_Iptal_Edilemez()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 1);
        _servis.IptalEt(siparis.Id);

        Assert.Throws<SiparisKapaliException>(() => _servis.IptalEt(siparis.Id));
        // Stok ikinci kez geri eklenmemiş olmalı.
        Assert.Equal(1200, Malzeme("Süt").StokMiktari);
    }

    [Fact]
    public void Siparis_Islemleri_Sonrasi_Stok_Hareketlerin_Toplamina_Esittir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        SiparisKalemi latte = _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);
        _servis.KalemEkle(siparis.Id, UrunId("Sıcak Çikolata"), 1);
        _servis.KalemCikar(siparis.Id, latte.Id);
        _servis.KalemEkle(siparis.Id, UrunId("Buzlu Latte"), 1);
        _servis.IptalEt(siparis.Id);

        var hareketler = _db.Context.StokHareketleri.ToList();
        foreach (Malzeme malzeme in _db.Context.Malzemeler.ToList())
        {
            decimal toplam = hareketler.Where(h => h.MalzemeId == malzeme.Id).Sum(h => h.Miktar);
            Assert.Equal(malzeme.StokMiktari, toplam);
        }
    }

    // ---- Kupon ve indirim ----

    [Fact]
    public void Happy_Hour_Ve_Kupon_Birlikte_100_Lirayi_72_Yapar()
    {
        _saat = new DateTime(2026, 11, 19, 16, 0, 0);   // happy hour içinde
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Americano"), 1);   // 100 TL

        _servis.KuponUygula(siparis.Id, "hosgeldin10");

        Assert.Equal(100, siparis.AraToplam);
        Assert.Equal(72, siparis.Toplam);
        Assert.Equal(28, siparis.Indirim);
    }

    [Fact]
    public void Suresi_Dolmus_Kupon_Uygulanamaz()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Americano"), 1);

        Assert.Throws<GecersizIndirimException>(() => _servis.KuponUygula(siparis.Id, "ESKI20"));
        Assert.Equal(100, siparis.Toplam);
    }

    [Fact]
    public void Pasif_Ya_Da_Olmayan_Kupon_Uygulanamaz()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Americano"), 1);
        Kupon kupon = _db.Context.Kuponlar.First(k => k.Kod == "OGRENCI15");
        kupon.Aktif = false;
        _db.Context.SaveChanges();

        Assert.Throws<GecersizIndirimException>(() => _servis.KuponUygula(siparis.Id, "OGRENCI15"));
        Assert.Throws<GecersizIndirimException>(() => _servis.KuponUygula(siparis.Id, "YOKBOYLEKUPON"));
    }

    [Fact]
    public void KuponKaldir_Toplami_Eski_Haline_Getirir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Americano"), 1);
        _servis.KuponUygula(siparis.Id, "HOSGELDIN10");
        Assert.Equal(90, siparis.Toplam);

        _servis.KuponKaldir(siparis.Id);

        Assert.Equal(100, siparis.Toplam);
    }

    [Fact]
    public void Turkce_Buyuk_I_Ile_Yazilan_Kupon_Da_Kabul_Edilir()
    {
        // Türkçe klavyede "i" büyütülünce "İ" oluyor; kod yine bulunmalı.
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Americano"), 1);

        _servis.KuponUygula(siparis.Id, "HOSGELDİN10");

        Assert.Equal(90, siparis.Toplam);
    }

    [Fact]
    public void Icinde_Turkce_I_Olan_Kodla_Kaydedilen_Kupon_Uygulanabilir()
    {
        // Kupon ekranında "YENİ10" yazılan kod ile sipariş ekranında yazılan kod aynı biçime gelmeli.
        _db.Context.Kuponlar.Add(new Kupon { Kod = "YENİ10", Oran = 0.10m, BitisTarihi = _saat.AddDays(30) });
        _db.Context.SaveChanges();
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Americano"), 1);

        _servis.KuponUygula(siparis.Id, "yeni10");

        Assert.Equal(90, siparis.Toplam);
    }

    // ---- Hesap isteme ----

    [Fact]
    public void HesapIste_Sonrasi_Kalem_Eklenemez_Geri_Alinca_Eklenir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Çay"), 1);

        _servis.HesapIste(siparis.Id);
        Assert.Equal(MasaDurumu.HesapBekliyor, Masa().Durum);
        Assert.Throws<InvalidOperationException>(() => _servis.KalemEkle(siparis.Id, UrunId("Çay"), 1));

        _servis.HesabiGeriAl(siparis.Id);
        _servis.KalemEkle(siparis.Id, UrunId("Çay"), 1);

        Assert.Equal(MasaDurumu.Dolu, Masa().Durum);
        Assert.Equal(2, siparis.Kalemler.Count);
    }

    [Fact]
    public void Bos_Siparis_Icin_Hesap_Istenemez()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);

        Assert.Throws<InvalidOperationException>(() => _servis.HesapIste(siparis.Id));
    }

    // ---- Ödeme ve kapanış ----

    [Fact]
    public void Coklu_Odeme_Toplama_Ulasinca_Siparis_Kapanir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);        // 240
        _servis.KalemEkle(siparis.Id, UrunId("Cheesecake"), 1);   // 160

        _servis.OdemeAl(siparis.Id, new NakitOdeme(), 150);
        Assert.Equal(SiparisDurumu.HesapIstendi, siparis.Durum);
        Assert.Equal(250, siparis.KalanTutar);

        _servis.OdemeAl(siparis.Id, new KartOdeme(), 250);

        Assert.Equal(SiparisDurumu.Kapandi, siparis.Durum);
        Assert.NotNull(siparis.Kapanis);
        Assert.Equal(MasaDurumu.Bos, Masa().Durum);
        Assert.Equal(2, siparis.Odemeler.Count);
    }

    [Fact]
    public void Nakitte_Para_Ustu_Hesaplanir_Ama_Net_Tutar_Kaydedilir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 1);   // 120

        OdemeSonucu sonuc = _servis.OdemeAl(siparis.Id, new NakitOdeme(), 200);

        Assert.Equal(80, sonuc.ParaUstu);
        Assert.Equal(120, siparis.Odemeler.Single().Tutar);
        Assert.Equal(SiparisDurumu.Kapandi, siparis.Durum);
    }

    [Fact]
    public void Kartta_Fazla_Odeme_Reddedilir_Ve_Siparis_Acik_Kalir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 1);

        Assert.Throws<GecersizOdemeException>(() => _servis.OdemeAl(siparis.Id, new KartOdeme(), 500));

        Assert.Empty(siparis.Odemeler);
        Assert.Equal(SiparisDurumu.Acik, siparis.Durum);
    }

    [Fact]
    public void Odeme_Alindiktan_Sonra_Kalem_Degismez_Ve_Siparis_Iptal_Edilemez()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        SiparisKalemi kalem = _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);
        _servis.OdemeAl(siparis.Id, new NakitOdeme(), 100);

        Assert.Throws<SiparisKapaliException>(() => _servis.KalemEkle(siparis.Id, UrunId("Çay"), 1));
        Assert.Throws<SiparisKapaliException>(() => _servis.KalemCikar(siparis.Id, kalem.Id));
        Assert.Throws<SiparisKapaliException>(() => _servis.IptalEt(siparis.Id));
        Assert.Throws<SiparisKapaliException>(() => _servis.HesabiGeriAl(siparis.Id));
        Assert.Throws<SiparisKapaliException>(() => _servis.KuponUygula(siparis.Id, "HOSGELDIN10"));
    }

    [Fact]
    public void Kapanmis_Siparis_Degistirilemez()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Çay"), 1);
        _servis.OdemeAl(siparis.Id, new KartOdeme(), 40);

        Assert.Throws<SiparisKapaliException>(() => _servis.KalemEkle(siparis.Id, UrunId("Çay"), 1));
        Assert.Throws<SiparisKapaliException>(() => _servis.OdemeAl(siparis.Id, new NakitOdeme(), 10));
        Assert.Throws<SiparisKapaliException>(() => _servis.IptalEt(siparis.Id));
    }

    // ---- Hazırlık süresi ----

    [Fact]
    public void TahminiHazirlikDk_En_Uzun_Suren_Kalemi_Alir()
    {
        Siparis siparis = _servis.SiparisAc(_masaId, _personelId);
        _servis.KalemEkle(siparis.Id, UrunId("Latte"), 2);            // 4 + 1 = 5 dk
        _servis.KalemEkle(siparis.Id, UrunId("Tavuklu Sandviç"), 2);  // 10 x 2 = 20 dk
        _servis.KalemEkle(siparis.Id, UrunId("Cheesecake"), 3);       // 2 dk

        Assert.Equal(20, _servis.TahminiHazirlikDk(siparis));
    }

    private int UrunId(string ad) => _db.Context.Urunler.First(u => u.Ad == ad).Id;

    private Malzeme Malzeme(string ad) => _db.Context.Malzemeler.First(m => m.Ad == ad);

    private Masa Masa() => _db.Context.Masalar.First(m => m.Id == _masaId);
}
