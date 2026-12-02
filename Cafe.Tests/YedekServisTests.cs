using System.Net;
using Cafe.Business.YapayZeka;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

/// <summary>
/// Yedek modun (YedekAiService) ve yedeğe geçişin (YedekliAiService) testleri.
/// Asıl servis yerine istenen hatayı fırlatan sahte bir servis kullanılır.
/// </summary>
public class YedekServisTests
{
    private static readonly List<MenuUrunu> Menu = new List<MenuUrunu>
    {
        new MenuUrunu { Id = 1, Ad = "Çay", Kategori = "Sıcak İçecekler", Aciklama = "Demlik çay" },
        new MenuUrunu { Id = 2, Ad = "Latte", Kategori = "Sıcak İçecekler", Aciklama = "Sütlü kahve" },
        new MenuUrunu { Id = 3, Ad = "Türk Kahvesi", Kategori = "Sıcak İçecekler", Aciklama = "Orta şekerli" },
        new MenuUrunu { Id = 4, Ad = "Ihlamur", Kategori = "Sıcak İçecekler", Aciklama = "Ballı" },
        new MenuUrunu { Id = 5, Ad = "Brownie", Kategori = "Tatlılar", Aciklama = "Çikolatalı kek" }
    };

    // ---------- Yedek mod: menü önerisi ----------

    [Fact]
    public async Task Yedek_Servis_En_Fazla_Uc_Oneri_Verir()
    {
        var sonuc = await new YedekAiService().MenuOnerisiAlAsync("sıcak içecek", Menu);

        Assert.Equal(new[] { 1, 2, 3 }, sonuc.Deger.Select(o => o.UrunId));   // dördüncü eşleşme (Ihlamur) alınmaz
    }

    [Fact]
    public async Task Yedek_Servis_Kategori_Adinda_Da_Arar()
    {
        var sonuc = await new YedekAiService().MenuOnerisiAlAsync("tatlılar", Menu);

        Assert.Equal(5, Assert.Single(sonuc.Deger).UrunId);
    }

    [Theory]
    [InlineData("ILIK IHLAMUR", 4)]        // büyük I küçülünce "ı" olmalı
    [InlineData("ÇİKOLATALI", 5)]          // büyük İ küçülünce "i" olmalı
    public async Task Yedek_Servis_Turkce_Buyuk_Harfle_Yazilani_Bulur(string istek, int beklenenId)
    {
        var sonuc = await new YedekAiService().MenuOnerisiAlAsync(istek, Menu);

        Assert.Equal(beklenenId, Assert.Single(sonuc.Deger).UrunId);
    }

    [Theory]
    [InlineData("bir şey istiyorum")]      // hepsi anlam taşımayan kelimeler
    [InlineData("ve bu de")]               // 3 harften kısa kelimeler
    [InlineData("pizza")]                  // menüde yok
    [InlineData("")]
    [InlineData(null)]
    public async Task Yedek_Servis_Eslesme_Yoksa_Bos_Liste_Doner(string? istek)
    {
        var sonuc = await new YedekAiService().MenuOnerisiAlAsync(istek!, Menu);

        Assert.Empty(sonuc.Deger);
        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
    }

    [Fact]
    public async Task Yedek_Servis_Gerekcede_Eslesen_Kelimeyi_Yazar()
    {
        var sonuc = await new YedekAiService().MenuOnerisiAlAsync("Sütlü, köpüklü olsun.", Menu);

        var oneri = Assert.Single(sonuc.Deger);
        Assert.Equal(2, oneri.UrunId);
        Assert.Equal("\"sütlü\" kelimesiyle eşleşti.", oneri.Gerekce);
    }

    // ---------- Yedek mod: rapor niyeti ve anlatım ----------

    [Theory]
    [InlineData("Garsonlar ne kadar satış yaptı?", RaporTuru.PersonelSatisi, 7)]
    [InlineData("Bugün ne kadar kazandık?", RaporTuru.GunlukCiro, 1)]
    [InlineData("DÜN CİROMUZ NEYDİ?", RaporTuru.GunlukCiro, 2)]
    [InlineData("Aylık ciro ne kadar?", RaporTuru.GunlukCiro, 30)]
    [InlineData("Bu ayın en çok satanı ne?", RaporTuru.EnCokSatan, 30)]
    [InlineData("Kritik stok var mı?", RaporTuru.KritikStok, 7)]
    public async Task Yedek_Servis_Soruyu_Tur_Ve_Gun_Sayisina_Cevirir(string soru, RaporTuru tur, int gun)
    {
        var sonuc = await new YedekAiService().RaporNiyetiBelirleAsync(soru);

        Assert.Equal(tur, sonuc.Deger.Tur);
        Assert.Equal(gun, sonuc.Deger.GunSayisi);
    }

    [Theory]
    [InlineData("En çok hangi saatte sipariş geliyor?", RaporTuru.SaatlikYogunluk)]
    [InlineData("En çok yoğunluk ne zaman oluyor?", RaporTuru.SaatlikYogunluk)]
    [InlineData("Bu hafta en çok ciro hangi gündü?", RaporTuru.GunlukCiro)]
    [InlineData("En çok satan ürün hangisi?", RaporTuru.EnCokSatan)]
    public async Task Yedek_Servis_En_Cok_Kelimesine_En_Son_Bakar(string soru, RaporTuru tur)
    {
        var sonuc = await new YedekAiService().RaporNiyetiBelirleAsync(soru);

        Assert.Equal(tur, sonuc.Deger.Tur);
    }

    [Theory]
    [InlineData("Bu hafta kaç çay sattık?")]       // "çay" içindeki "ay" bir ay demek değildir
    [InlineData("Saray tatlısı kaç tane gitti?")]
    public async Task Yedek_Servis_Kelime_Icindeki_Ay_Hecesini_Ay_Saymaz(string soru)
    {
        var sonuc = await new YedekAiService().RaporNiyetiBelirleAsync(soru);

        Assert.Equal(7, sonuc.Deger.GunSayisi);
    }

    [Theory]
    [InlineData("Bugün ciro ne?")]
    [InlineData("Bu ay en çok ne sattık?")]
    [InlineData("Hava nasıl?")]
    [InlineData("")]
    public async Task Yedek_Servis_Niyeti_Her_Zaman_Sinirlar_Icindedir(string soru)
    {
        var sonuc = await new YedekAiService().RaporNiyetiBelirleAsync(soru);

        Assert.Null(Record.Exception(() => sonuc.Deger.Dogrula()));
    }

    [Fact]
    public async Task Yedek_Servis_Hesaplanan_Sonucu_Degistirmeden_Doner()
    {
        var sonuc = await new YedekAiService().RaporuAnlatAsync("Bugün ciro?", "  Toplam ciro: 1.250,00 ₺\n");

        Assert.Equal("Toplam ciro: 1.250,00 ₺", sonuc.Deger);
        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
    }

    // ---------- Yedeğe geçiş ----------

    [Fact]
    public async Task Yedekli_Servis_Asil_Basariliysa_Yedegi_Hic_Cagirmaz()
    {
        var asil = new SahteServis();
        var yedek = new SahteServis { Kaynak = AiKaynagi.Yedek };
        var servis = new YedekliAiService(asil, yedek);

        var menu = await servis.MenuOnerisiAlAsync("çay", Menu);
        var niyet = await servis.RaporNiyetiBelirleAsync("Bugün ciro?");
        var ozet = await servis.RaporuAnlatAsync("Bugün ciro?", "Toplam ciro: 100,00 ₺");

        Assert.Equal(3, asil.CagriSayisi);
        Assert.Equal(0, yedek.CagriSayisi);
        Assert.Equal(AiKaynagi.Gemini, menu.Kaynak);
        Assert.Equal(AiKaynagi.Gemini, niyet.Kaynak);
        Assert.Equal(AiKaynagi.Gemini, ozet.Kaynak);
        Assert.Null(ozet.YedekNedeni);
    }

    [Fact]
    public async Task Yedekli_Servis_Uc_Islemde_De_Yedege_Gecer()
    {
        var asil = new SahteServis { Hata = new AiAnahtariYokException() };
        var servis = new YedekliAiService(asil, new YedekAiService());

        var menu = await servis.MenuOnerisiAlAsync("brownie", Menu);
        var niyet = await servis.RaporNiyetiBelirleAsync("Bugün ciro?");
        var ozet = await servis.RaporuAnlatAsync("Bugün ciro?", "Toplam ciro: 100,00 ₺");

        Assert.Equal(5, Assert.Single(menu.Deger).UrunId);
        Assert.Equal(RaporTuru.GunlukCiro, niyet.Deger.Tur);
        Assert.Equal("Toplam ciro: 100,00 ₺", ozet.Deger);
        Assert.Equal("Gemini anahtarı girilmemiş", menu.YedekNedeni);
        Assert.Equal("Gemini anahtarı girilmemiş", niyet.YedekNedeni);
        Assert.Equal("Gemini anahtarı girilmemiş", ozet.YedekNedeni);
    }

    [Fact]
    public async Task Yedekli_Servis_Baglanti_Kurulamazsa_Yedege_Gecer()
    {
        var asil = new SahteServis { Hata = new HttpRequestException("Sunucu adı çözülemedi.") };
        var servis = new YedekliAiService(asil, new YedekAiService());

        var sonuc = await servis.RaporNiyetiBelirleAsync("Bugün ciro?");

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini'ye bağlanılamadı", sonuc.YedekNedeni);
    }

    [Fact]
    public async Task Yedekli_Servis_Sunucu_Hatasinda_Yedege_Gecer()
    {
        var asil = new SahteServis
        {
            Hata = new HttpRequestException("Gemini hata kodu döndürdü: 503.", null, HttpStatusCode.ServiceUnavailable)
        };
        var servis = new YedekliAiService(asil, new YedekAiService());

        var sonuc = await servis.RaporNiyetiBelirleAsync("Bugün ciro?");

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini'ye bağlanılamadı", sonuc.YedekNedeni);   // kota mesajı yalnızca 429 içindir
    }

    [Fact]
    public async Task Yedekli_Servis_Beklenmeyen_Hatada_Yedege_Gecer()
    {
        var asil = new SahteServis { Hata = new InvalidOperationException("beklenmeyen durum") };
        var servis = new YedekliAiService(asil, new YedekAiService());

        var sonuc = await servis.MenuOnerisiAlAsync("çay", Menu);

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini kullanılamadı", sonuc.YedekNedeni);
        Assert.Equal(1, Assert.Single(sonuc.Deger).UrunId);
    }

    [Fact]
    public async Task Yedekli_Servis_Hata_Ayrintisini_Nedene_Yazmaz()
    {
        var asil = new SahteServis { Hata = new HttpRequestException("adres: https://ornek.test?key=gizli-deger") };
        var servis = new YedekliAiService(asil, new YedekAiService());

        var sonuc = await servis.RaporuAnlatAsync("Bugün ciro?", "Toplam ciro: 100,00 ₺");

        Assert.DoesNotContain("gizli-deger", sonuc.YedekNedeni);
        Assert.DoesNotContain("ornek.test", sonuc.YedekNedeni);
    }

    [Fact]
    public async Task Yedekli_Servis_Kullanici_Iptalinde_Yedegi_Cagirmaz()
    {
        var asil = new SahteServis { Hata = new OperationCanceledException() };
        var yedek = new SahteServis { Kaynak = AiKaynagi.Yedek };
        var servis = new YedekliAiService(asil, yedek);
        using var iptal = new CancellationTokenSource();
        iptal.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => servis.RaporNiyetiBelirleAsync("Bugün ciro?", iptal.Token));

        Assert.Equal(0, yedek.CagriSayisi);
    }

    [Fact]
    public async Task Yedekli_Servis_Kullanici_Iptal_Etmediyse_Kesilen_Istekte_Yedege_Gecer()
    {
        // İstek kullanıcı vazgeçmeden kesildiyse (ör. bağlantı koptu) bu bir iptal değil, hatadır.
        var asil = new SahteServis { Hata = new TaskCanceledException() };
        var servis = new YedekliAiService(asil, new YedekAiService());

        var sonuc = await servis.RaporNiyetiBelirleAsync("Bugün ciro?");

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini kullanılamadı", sonuc.YedekNedeni);
    }

    [Fact]
    public async Task Yedekli_Servis_Yedek_De_Hata_Verirse_Hatayi_Gizlemez()
    {
        var asil = new SahteServis { Hata = new TimeoutException() };
        var yedek = new SahteServis { Hata = new InvalidOperationException("yedek de çalışmadı") };
        var servis = new YedekliAiService(asil, yedek);

        var hata = await Assert.ThrowsAsync<InvalidOperationException>(() => servis.MenuOnerisiAlAsync("çay", Menu));

        Assert.Equal("yedek de çalışmadı", hata.Message);
    }

    // ---------- Yardımcılar ----------

    /// <summary>Kaç kez çağrıldığını sayan, istenirse hata fırlatan sahte servis.</summary>
    private class SahteServis : IAiService
    {
        public Exception? Hata { get; set; }
        public AiKaynagi Kaynak { get; set; } = AiKaynagi.Gemini;
        public int CagriSayisi { get; private set; }

        public Task<AiSonucu<List<MenuOnerisi>>> MenuOnerisiAlAsync(string istek, IReadOnlyList<MenuUrunu> menu,
            CancellationToken iptal = default)
        {
            Say();
            return Task.FromResult(new AiSonucu<List<MenuOnerisi>>(new List<MenuOnerisi>(), Kaynak));
        }

        public Task<AiSonucu<RaporNiyeti>> RaporNiyetiBelirleAsync(string soru, CancellationToken iptal = default)
        {
            Say();
            return Task.FromResult(new AiSonucu<RaporNiyeti>(new RaporNiyeti(), Kaynak));
        }

        public Task<AiSonucu<string>> RaporuAnlatAsync(string soru, string hesaplananSonuc, CancellationToken iptal = default)
        {
            Say();
            return Task.FromResult(new AiSonucu<string>("Özet", Kaynak));
        }

        private void Say()
        {
            CagriSayisi++;
            if (Hata != null)
                throw Hata;
        }
    }
}
