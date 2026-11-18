using Cafe.Models.Entities;
using Cafe.Models.Enums;

namespace Cafe.Data;

/// <summary>
/// Veritabanı boşsa örnek başlangıç verisini yükler. Böylece projeyi
/// ilk kez açan kişi hazır menü, masa ve stokla karşılaşır.
/// </summary>
public static class SeedData
{
    public static void Yukle(CafeDbContext context)
    {
        // Daha önce yüklendiyse tekrar yükleme.
        if (context.Kategoriler.Any())
            return;

        var sicakIcecek = new Kategori { Ad = "Sıcak İçecekler" };
        var sogukIcecek = new Kategori { Ad = "Soğuk İçecekler" };
        var yemek = new Kategori { Ad = "Yemekler" };
        var tatli = new Kategori { Ad = "Tatlılar" };
        context.Kategoriler.AddRange(sicakIcecek, sogukIcecek, yemek, tatli);

        // Süt stoğu bilerek kritik seviyeye yakın tutuldu (kritik stok uyarısı denenebilsin diye).
        var kahve = MalzemeEkle(context, "Kahve Çekirdeği", "g", 2000, 300);
        var sut = MalzemeEkle(context, "Süt", "ml", 1200, 800);
        var cay = MalzemeEkle(context, "Çay", "g", 1000, 150);
        var kakao = MalzemeEkle(context, "Kakao", "g", 500, 100);
        var limon = MalzemeEkle(context, "Limon", "adet", 40, 10);
        var seker = MalzemeEkle(context, "Şeker", "g", 3000, 500);
        var ekmek = MalzemeEkle(context, "Tost Ekmeği", "adet", 60, 12);
        var kasar = MalzemeEkle(context, "Kaşar Peyniri", "g", 1500, 300);
        var tavuk = MalzemeEkle(context, "Tavuk Göğsü", "g", 2000, 400);
        var cheesecake = MalzemeEkle(context, "Cheesecake Dilimi", "adet", 12, 3);
        var brownie = MalzemeEkle(context, "Brownie Dilimi", "adet", 10, 3);
        var meyve = MalzemeEkle(context, "Mevsim Meyvesi", "g", 2000, 400);

        var urunler = new List<Urun>
        {
            new Icecek
            {
                Ad = "Latte", Fiyat = 120, Kategori = sicakIcecek, HazirlamaSuresi = 4,
                Alerjenler = Alerjen.Sut, Aciklama = "Espresso ve buharla ısıtılmış süt.",
                Receteler = { Recete(kahve, 18), Recete(sut, 200) }
            },
            new Icecek
            {
                Ad = "Americano", Fiyat = 100, Kategori = sicakIcecek, HazirlamaSuresi = 3,
                Aciklama = "Sıcak suyla uzatılmış espresso.",
                Receteler = { Recete(kahve, 18) }
            },
            new Icecek
            {
                Ad = "Türk Kahvesi", Fiyat = 90, Kategori = sicakIcecek, HazirlamaSuresi = 5,
                Boy = IcecekBoyu.Kucuk,
                Receteler = { Recete(kahve, 10), Recete(seker, 5) }
            },
            new Icecek
            {
                Ad = "Çay", Fiyat = 40, Kategori = sicakIcecek, HazirlamaSuresi = 1,
                Boy = IcecekBoyu.Kucuk,
                Receteler = { Recete(cay, 3) }
            },
            new Icecek
            {
                Ad = "Sıcak Çikolata", Fiyat = 130, Kategori = sicakIcecek, HazirlamaSuresi = 4,
                Alerjenler = Alerjen.Sut,
                Receteler = { Recete(kakao, 25), Recete(sut, 220), Recete(seker, 10) }
            },
            new Icecek
            {
                Ad = "Limonata", Fiyat = 95, Kategori = sogukIcecek, HazirlamaSuresi = 2,
                SicakMi = false, Aciklama = "Taze sıkılmış limonla.",
                Receteler = { Recete(limon, 1), Recete(seker, 20) }
            },
            new Icecek
            {
                Ad = "Buzlu Latte", Fiyat = 130, Kategori = sogukIcecek, HazirlamaSuresi = 3,
                SicakMi = false, Boy = IcecekBoyu.Buyuk, Alerjenler = Alerjen.Sut,
                Receteler = { Recete(kahve, 18), Recete(sut, 180) }
            },
            // Reçetesi olmayan ürün: hazır satıldığı için stok takibi yapılmaz.
            new Icecek
            {
                Ad = "Su", Fiyat = 25, Kategori = sogukIcecek, HazirlamaSuresi = 0,
                SicakMi = false, Boy = IcecekBoyu.Kucuk
            },
            new Yemek
            {
                Ad = "Kaşarlı Tost", Fiyat = 140, Kategori = yemek, HazirlamaSuresi = 6,
                Alerjenler = Alerjen.Sut | Alerjen.Gluten,
                Receteler = { Recete(ekmek, 2), Recete(kasar, 60) }
            },
            new Yemek
            {
                Ad = "Tavuklu Sandviç", Fiyat = 210, Kategori = yemek, HazirlamaSuresi = 10,
                Alerjenler = Alerjen.Gluten,
                Receteler = { Recete(ekmek, 2), Recete(tavuk, 120) }
            },
            new Tatli
            {
                Ad = "Cheesecake", Fiyat = 160, Kategori = tatli, HazirlamaSuresi = 2,
                Alerjenler = Alerjen.Sut | Alerjen.Gluten | Alerjen.Yumurta,
                Receteler = { Recete(cheesecake, 1) }
            },
            new Tatli
            {
                Ad = "Brownie", Fiyat = 150, Kategori = tatli, HazirlamaSuresi = 2,
                Alerjenler = Alerjen.Sut | Alerjen.Gluten | Alerjen.Yumurta | Alerjen.Kuruyemis,
                Receteler = { Recete(brownie, 1) }
            },
            new Tatli
            {
                Ad = "Meyve Tabağı", Fiyat = 135, Kategori = tatli, HazirlamaSuresi = 3,
                Aciklama = "Mevsim meyvelerinden hazırlanır.",
                Receteler = { Recete(meyve, 250) }
            }
        };
        context.Urunler.AddRange(urunler);

        for (int no = 1; no <= 8; no++)
        {
            context.Masalar.Add(new Masa { No = no, Kapasite = no <= 4 ? 2 : 4 });
        }

        context.Personeller.AddRange(
            new Personel { Ad = "Elif Yıldız", Rol = "Garson" },
            new Personel { Ad = "Mert Kaya", Rol = "Garson" },
            new Personel { Ad = "Zeynep Arslan", Rol = "Kasiyer" });

        context.Musteriler.AddRange(
            new Musteri { Ad = "Örnek Müşteri 1", Telefon = "05550000001" },
            new Musteri { Ad = "Örnek Müşteri 2" });

        context.Kuponlar.AddRange(
            new Kupon { Kod = "HOSGELDIN10", Oran = 0.10m, BitisTarihi = DateTime.Today.AddYears(1) },
            new Kupon { Kod = "OGRENCI15", Oran = 0.15m, BitisTarihi = DateTime.Today.AddYears(1) },
            // Süresi dolmuş kupon: geçersiz kupon uyarısını denemek için.
            new Kupon { Kod = "ESKI20", Oran = 0.20m, BitisTarihi = DateTime.Today.AddDays(-30) });

        context.SaveChanges();
    }

    /// <summary>
    /// Malzemeyi ekler ve başlangıç stoğunu Giris hareketi olarak da yazar.
    /// Böylece StokMiktari her zaman hareketlerin toplamına eşit kalır.
    /// </summary>
    private static Malzeme MalzemeEkle(CafeDbContext context, string ad, string birim, decimal baslangicStok, decimal kritikSeviye)
    {
        var malzeme = new Malzeme { Ad = ad, Birim = birim, KritikSeviye = kritikSeviye };
        malzeme.StokEkle(baslangicStok);
        context.Malzemeler.Add(malzeme);

        context.StokHareketleri.Add(new StokHareketi
        {
            Malzeme = malzeme,
            Miktar = baslangicStok,
            Tip = StokHareketTipi.Giris,
            Aciklama = "Başlangıç stoğu"
        });

        return malzeme;
    }

    private static UrunMalzeme Recete(Malzeme malzeme, decimal miktar)
    {
        return new UrunMalzeme { Malzeme = malzeme, Miktar = miktar };
    }
}
