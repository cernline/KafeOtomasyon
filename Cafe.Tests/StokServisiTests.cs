using Cafe.Business;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

public class StokServisiTests
{
    [Fact]
    public void StokGirisi_Stogu_Artirir_Ve_Giris_Hareketi_Yazar()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");

        servis.StokGirisi(sut.Id, 5000, "Haftalık alım");

        Assert.Equal(6200, sut.StokMiktari);
        var sonHareket = servis.Hareketler(sut.Id).First();
        Assert.Equal(StokHareketTipi.Giris, sonHareket.Tip);
        Assert.Equal(5000, sonHareket.Miktar);
    }

    [Fact]
    public void FireKaydet_Stogu_Azaltir_Ve_Nedeni_Yazar()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");

        servis.FireKaydet(sut.Id, 200, "Döküldü");

        Assert.Equal(1000, sut.StokMiktari);
        var sonHareket = servis.Hareketler(sut.Id).First();
        Assert.Equal(StokHareketTipi.Fire, sonHareket.Tip);
        Assert.Equal(-200, sonHareket.Miktar);
        Assert.Equal("Döküldü", sonHareket.Aciklama);
    }

    [Fact]
    public void FireKaydet_Neden_Bos_Olamaz()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");

        Assert.Throws<ArgumentException>(() => servis.FireKaydet(sut.Id, 200, " "));
    }

    [Fact]
    public void FireKaydet_Stoktan_Fazlasi_Dusulemez()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");

        Assert.Throws<YetersizStokException>(() => servis.FireKaydet(sut.Id, 99999, "Hata"));
    }

    [Theory]
    [InlineData(1500, 300)]    // rafta fazla çıktı
    [InlineData(1000, -200)]   // rafta eksik çıktı
    public void SayimDuzelt_Farki_Duzeltme_Hareketi_Olarak_Yazar(decimal sayilan, decimal beklenenFark)
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");

        servis.SayimDuzelt(sut.Id, sayilan);

        Assert.Equal(sayilan, sut.StokMiktari);
        var sonHareket = servis.Hareketler(sut.Id).First();
        Assert.Equal(StokHareketTipi.Duzeltme, sonHareket.Tip);
        Assert.Equal(beklenenFark, sonHareket.Miktar);
    }

    [Fact]
    public void SayimDuzelt_Fark_Yoksa_Hareket_Yazmaz()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");

        servis.SayimDuzelt(sut.Id, 1200);

        Assert.Single(servis.Hareketler(sut.Id));
    }

    [Fact]
    public void KritikStoklar_Kritik_Seviyeye_Inen_Malzemeyi_Listeler()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");
        Assert.Empty(servis.KritikStoklar());

        servis.FireKaydet(sut.Id, 400, "Bozuldu");

        Malzeme kritik = Assert.Single(servis.KritikStoklar());
        Assert.Equal("Süt", kritik.Ad);
    }

    [Fact]
    public void Islemler_Sonrasi_Stok_Miktari_Hareketlerin_Toplamina_Esittir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var servis = new StokServisi(db.Context);
        var sut = db.Context.Malzemeler.First(m => m.Ad == "Süt");

        servis.StokGirisi(sut.Id, 3000);
        servis.FireKaydet(sut.Id, 150, "Döküldü");
        servis.SayimDuzelt(sut.Id, 4000);

        decimal hareketToplami = servis.Hareketler(sut.Id).Sum(h => h.Miktar);
        Assert.Equal(sut.StokMiktari, hareketToplami);
    }
}
