using Cafe.Business;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

public class CrudControllerTests
{
    [Fact]
    public void Ekle_Ve_Listele_Calisir()
    {
        using var db = new TestVeritabani();
        var kontrol = new CrudController<Kategori>(db.Context);

        kontrol.Ekle(new Kategori { Ad = "Tatlılar" });
        kontrol.Ekle(new Kategori { Ad = "Eski Menü", Aktif = false });

        Assert.Equal(2, kontrol.Listele().Count);
        Assert.Single(kontrol.Listele(sadeceAktif: true));
    }

    [Fact]
    public void Guncelle_Degisikligi_Kaydeder()
    {
        using var db = new TestVeritabani();
        var kontrol = new CrudController<Personel>(db.Context);
        var personel = new Personel { Ad = "Ali", Rol = "Garson" };
        kontrol.Ekle(personel);

        personel.Rol = "Kasiyer";
        kontrol.Guncelle(personel);

        Assert.Equal("Kasiyer", kontrol.Getir(personel.Id)!.Rol);
    }

    [Fact]
    public void Referansi_Olmayan_Kayit_Gercekten_Silinir()
    {
        using var db = new TestVeritabani();
        var kontrol = new CrudController<Kupon>(db.Context);
        var kupon = new Kupon { Kod = "TEST10", Oran = 0.10m, BitisTarihi = DateTime.Today.AddDays(10) };
        kontrol.Ekle(kupon);

        SilmeSonucu sonuc = kontrol.Sil(kupon);

        Assert.Equal(SilmeSonucu.Silindi, sonuc);
        Assert.Empty(kontrol.Listele());
    }

    [Fact]
    public void Sipariste_Kullanilan_Personel_Silinmez_Pasiflesir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var personel = db.Context.Personeller.First();
        SiparisOlustur(db, personelId: personel.Id);
        var kontrol = new CrudController<Personel>(db.Context);

        SilmeSonucu sonuc = kontrol.Sil(personel);

        Assert.Equal(SilmeSonucu.Pasiflestirildi, sonuc);
        Assert.False(kontrol.Getir(personel.Id)!.Aktif);
    }

    [Fact]
    public void Sipariste_Satilan_Urun_Silinmez_Pasiflesir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var latte = db.Context.Urunler.First(u => u.Ad == "Latte");
        var siparis = SiparisOlustur(db);
        db.Context.SiparisKalemleri.Add(new SiparisKalemi
        {
            SiparisId = siparis.Id, UrunId = latte.Id, Adet = 1, BirimFiyat = latte.Fiyat
        });
        db.Context.SaveChanges();
        var kontrol = new CrudController<Urun>(db.Context);

        SilmeSonucu sonuc = kontrol.Sil(latte);

        Assert.Equal(SilmeSonucu.Pasiflestirildi, sonuc);
        Assert.False(kontrol.Getir(latte.Id)!.Aktif);
    }

    [Fact]
    public void Hic_Satilmamis_Urun_Recetesiyle_Birlikte_Silinir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var latte = db.Context.Urunler.First(u => u.Ad == "Latte");
        int latteId = latte.Id;
        Assert.True(db.Context.UrunMalzemeleri.Any(r => r.UrunId == latteId));
        var kontrol = new CrudController<Urun>(db.Context);

        SilmeSonucu sonuc = kontrol.Sil(latte);

        // Ürünün kendi reçete satırları referans sayılmaz, ürünle birlikte silinir.
        Assert.Equal(SilmeSonucu.Silindi, sonuc);
        Assert.False(db.Context.UrunMalzemeleri.Any(r => r.UrunId == latteId));
    }

    [Fact]
    public void Aktif_Urunu_Olan_Kategori_Silinemez()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var kategori = db.Context.Kategoriler.First(k => k.Ad == "Tatlılar");
        var kontrol = new CrudController<Kategori>(db.Context);

        Assert.Throws<SilmeEngellendiException>(() => kontrol.Sil(kategori));
        Assert.True(kontrol.Getir(kategori.Id)!.Aktif);
    }

    [Fact]
    public void Yalnizca_Pasif_Urunu_Olan_Kategori_Pasiflesir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var kategori = db.Context.Kategoriler.First(k => k.Ad == "Tatlılar");
        foreach (var urun in db.Context.Urunler.Where(u => u.KategoriId == kategori.Id))
        {
            urun.Aktif = false;
        }
        db.Context.SaveChanges();
        var kontrol = new CrudController<Kategori>(db.Context);

        SilmeSonucu sonuc = kontrol.Sil(kategori);

        Assert.Equal(SilmeSonucu.Pasiflestirildi, sonuc);
    }

    [Fact]
    public void Aktif_Urunun_Recetesindeki_Malzeme_Silinemez()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");
        var kontrol = new CrudController<Malzeme>(db.Context);

        Assert.Throws<SilmeEngellendiException>(() => kontrol.Sil(sut));
        Assert.True(kontrol.Getir(sut.Id)!.Aktif);
    }

    [Fact]
    public void Hic_Kullanilmamis_Malzeme_Silinir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var kontrol = new CrudController<Malzeme>(db.Context);
        var tarcin = new Malzeme { Ad = "Tarçın", Birim = "g" };
        kontrol.Ekle(tarcin);

        SilmeSonucu sonuc = kontrol.Sil(tarcin);

        Assert.Equal(SilmeSonucu.Silindi, sonuc);
    }

    [Theory]
    [InlineData(MasaDurumu.Dolu)]
    [InlineData(MasaDurumu.HesapBekliyor)]
    public void Bos_Olmayan_Masa_Silinemez(MasaDurumu durum)
    {
        using var db = new TestVeritabani(seedYukle: true);
        var masa = db.Context.Masalar.First();
        masa.Durum = durum;
        db.Context.SaveChanges();
        var kontrol = new CrudController<Masa>(db.Context);

        Assert.Throws<SilmeEngellendiException>(() => kontrol.Sil(masa));
        Assert.True(kontrol.Getir(masa.Id)!.Aktif);
    }

    [Fact]
    public void Bos_Ve_Siparissiz_Masa_Silinir_Siparisi_Olan_Pasiflesir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var masalar = db.Context.Masalar.OrderBy(m => m.No).ToList();
        var siparissizMasa = masalar[0];
        var gecmisiOlanMasa = masalar[1];
        var siparis = SiparisOlustur(db, masaId: gecmisiOlanMasa.Id);
        siparis.Durum = SiparisDurumu.Kapandi;
        db.Context.SaveChanges();
        var kontrol = new CrudController<Masa>(db.Context);

        Assert.Equal(SilmeSonucu.Silindi, kontrol.Sil(siparissizMasa));
        Assert.Equal(SilmeSonucu.Pasiflestirildi, kontrol.Sil(gecmisiOlanMasa));
    }

    /// <summary>Testlerde kullanılmak üzere seed verisinden basit bir sipariş oluşturur.</summary>
    private static Siparis SiparisOlustur(TestVeritabani db, int? masaId = null, int? personelId = null)
    {
        var siparis = new Siparis
        {
            MasaId = masaId ?? db.Context.Masalar.First().Id,
            PersonelId = personelId ?? db.Context.Personeller.First().Id
        };
        db.Context.Siparisler.Add(siparis);
        db.Context.SaveChanges();
        return siparis;
    }
}
