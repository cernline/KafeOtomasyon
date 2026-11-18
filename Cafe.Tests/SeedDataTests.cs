using Cafe.Data;
using Cafe.Models.Enums;

namespace Cafe.Tests;

public class SeedDataTests
{
    [Fact]
    public void Seed_Sonrasi_Temel_Kayitlar_Olusur()
    {
        using var db = new TestVeritabani(seedYukle: true);

        Assert.Equal(4, db.Context.Kategoriler.Count());
        Assert.Equal(8, db.Context.Masalar.Count());
        Assert.True(db.Context.Urunler.Count() >= 10);
        Assert.True(db.Context.Personeller.Any());
        Assert.True(db.Context.Kuponlar.Any());
    }

    [Fact]
    public void Seed_Iki_Kez_Calisinca_Kayitlar_Cogalmaz()
    {
        using var db = new TestVeritabani(seedYukle: true);
        int ilkUrunSayisi = db.Context.Urunler.Count();

        SeedData.Yukle(db.Context);

        Assert.Equal(ilkUrunSayisi, db.Context.Urunler.Count());
    }

    [Fact]
    public void Seed_Sonrasi_Stok_Miktari_Hareketlerin_Toplamina_Esittir()
    {
        using var db = new TestVeritabani(seedYukle: true);

        var malzemeler = db.Context.Malzemeler.ToList();
        // SQLite decimal toplamayı SQL'de yapamadığı için hareketler belleğe alınıp toplanıyor.
        var hareketler = db.Context.StokHareketleri.ToList();

        Assert.NotEmpty(malzemeler);
        foreach (var malzeme in malzemeler)
        {
            decimal hareketToplami = hareketler
                .Where(h => h.MalzemeId == malzeme.Id)
                .Sum(h => h.Miktar);

            Assert.Equal(malzeme.StokMiktari, hareketToplami);
        }
    }

    [Fact]
    public void Seed_Baslangic_Stoklari_Giris_Hareketi_Olarak_Yazilir()
    {
        using var db = new TestVeritabani(seedYukle: true);

        var hareketler = db.Context.StokHareketleri.ToList();

        Assert.Equal(db.Context.Malzemeler.Count(), hareketler.Count);
        Assert.All(hareketler, h => Assert.Equal(StokHareketTipi.Giris, h.Tip));
    }

    [Fact]
    public void Seed_Urunler_Dogru_Alt_Sinif_Olarak_Okunur()
    {
        using var db = new TestVeritabani(seedYukle: true);

        var urunler = db.Context.Urunler.ToList();

        Assert.Contains(urunler, u => u.Tip == UrunTipi.Icecek);
        Assert.Contains(urunler, u => u.Tip == UrunTipi.Yemek);
        Assert.Contains(urunler, u => u.Tip == UrunTipi.Tatli);
    }
}
