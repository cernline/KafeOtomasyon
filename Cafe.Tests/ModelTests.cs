using Cafe.Models.Entities;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

public class ModelTests
{
    [Fact]
    public void Malzeme_StokDus_Yeterli_Stokta_Miktari_Azaltir()
    {
        var sut = new Malzeme { Ad = "Süt", Birim = "ml" };
        sut.StokEkle(1000);

        sut.StokDus(200);

        Assert.Equal(800, sut.StokMiktari);
    }

    [Fact]
    public void Malzeme_StokDus_Yetersiz_Stokta_Hata_Verir()
    {
        var sut = new Malzeme { Ad = "Süt", Birim = "ml" };
        sut.StokEkle(100);

        var hata = Assert.Throws<YetersizStokException>(() => sut.StokDus(200));

        Assert.Equal("Süt", hata.MalzemeAdi);
        // Hata sonrası stok değişmemiş olmalı.
        Assert.Equal(100, sut.StokMiktari);
    }

    [Fact]
    public void Malzeme_Kritik_Seviyeye_Inince_KritikMi_True_Olur()
    {
        var sut = new Malzeme { Ad = "Süt", Birim = "ml", KritikSeviye = 800 };
        sut.StokEkle(1200);
        Assert.False(sut.KritikMi);

        sut.StokDus(400);

        Assert.True(sut.KritikMi);
    }

    [Fact]
    public void Urun_Fiyat_Sifir_Ya_Da_Negatif_Olamaz()
    {
        var latte = new Icecek { Ad = "Latte" };

        Assert.Throws<ArgumentOutOfRangeException>(() => latte.Fiyat = 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => latte.Fiyat = -5);
    }

    [Fact]
    public void Urun_Ad_Bos_Olamaz()
    {
        Assert.Throws<ArgumentException>(() => new Tatli { Ad = "  " });
    }

    [Fact]
    public void TahminiHazirlikDk_Her_Alt_Sinifta_Farkli_Hesaplanir()
    {
        // Aynı süre ve aynı adet, üç farklı sonuç (polimorfizm).
        Urun icecek = new Icecek { Ad = "Latte", HazirlamaSuresi = 4 };
        Urun yemek = new Yemek { Ad = "Tost", HazirlamaSuresi = 4 };
        Urun tatli = new Tatli { Ad = "Brownie", HazirlamaSuresi = 4 };

        Assert.Equal(6, icecek.TahminiHazirlikDk(3));   // 4 + 2
        Assert.Equal(12, yemek.TahminiHazirlikDk(3));   // 4 x 3
        Assert.Equal(4, tatli.TahminiHazirlikDk(3));    // adetten bağımsız
    }

    [Fact]
    public void Kupon_Suresi_Dolmussa_Gecersizdir()
    {
        var kupon = new Kupon { Kod = "eski20", Oran = 0.20m, BitisTarihi = new DateTime(2026, 1, 1) };

        Assert.True(kupon.GecerliMi(new DateTime(2026, 1, 1, 23, 0, 0)));
        Assert.False(kupon.GecerliMi(new DateTime(2026, 1, 2)));
        Assert.Equal("ESKI20", kupon.Kod);
    }

    [Fact]
    public void Kupon_Pasifse_Gecersizdir()
    {
        var kupon = new Kupon { Kod = "TEST", Oran = 0.10m, BitisTarihi = DateTime.Today.AddDays(5), Aktif = false };

        Assert.False(kupon.GecerliMi(DateTime.Today));
    }

    [Fact]
    public void Kupon_Orani_Sifir_Ile_Bir_Arasinda_Olmali()
    {
        var kupon = new Kupon { Kod = "TEST" };

        Assert.Throws<ArgumentOutOfRangeException>(() => kupon.Oran = 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => kupon.Oran = 1.5m);
        // %100 kuponda ödenecek tutar kalmaz ve sipariş kapatılamaz; bu yüzden kabul edilmez.
        Assert.Throws<ArgumentOutOfRangeException>(() => kupon.Oran = 1);
        kupon.Oran = 0.99m;
        Assert.Equal(0.99m, kupon.Oran);
    }

    [Theory]
    [InlineData("YENİ10", "YENI10")]
    [InlineData("yeni10", "YENI10")]
    [InlineData("ılık25", "ILIK25")]
    [InlineData(" İndirim20 ", "INDIRIM20")]
    public void Kupon_Kodu_Turkce_I_Harfleri_Duz_I_Olarak_Saklanir(string yazilan, string beklenen)
    {
        var kupon = new Kupon { Kod = yazilan };

        Assert.Equal(beklenen, kupon.Kod);
    }

    [Fact]
    public void Musteri_Telefonu_Cok_Kisaysa_Hata_Verir()
    {
        var musteri = new Musteri { Ad = "Örnek" };

        Assert.Throws<ArgumentException>(() => musteri.Telefon = "12345");
    }
}
