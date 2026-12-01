using System.Net;
using System.Text;
using System.Text.Json;
using Cafe.Business.YapayZeka;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

/// <summary>
/// Yapay zeka servislerinin testleri. Gerçek internete gidilmez; HttpClient'a
/// istenen cevabı veren sahte bir HttpMessageHandler verilir.
/// </summary>
public class YapayZekaTests
{
    private const string DenemeAnahtari = "deneme-anahtari";

    private static readonly List<MenuUrunu> Menu = new List<MenuUrunu>
    {
        new MenuUrunu { Id = 1, Ad = "Çay", Kategori = "Sıcak İçecekler", Aciklama = "Demlik çay" },
        new MenuUrunu { Id = 2, Ad = "Latte", Kategori = "Sıcak İçecekler", Aciklama = "Sütlü kahve" },
        new MenuUrunu { Id = 3, Ad = "Brownie", Kategori = "Tatlılar", Aciklama = "Çikolatalı kek" }
    };

    // ---------- Gemini: başarılı cevap ----------

    [Fact]
    public async Task Gemini_Menu_Onerisi_Basarili_Cevapta_Menudeki_Urunleri_Dondurur()
    {
        var handler = new SahteHandler(GeminiCevabi("{\"oneriler\":[{\"urunId\":3,\"gerekce\":\"Tatlı bir seçenek.\"}," +
                                                    "{\"urunId\":99,\"gerekce\":\"Menüde yok.\"}]}"));
        var servis = GeminiOlustur(handler);

        var sonuc = await servis.MenuOnerisiAlAsync("tatlı bir şey", Menu);

        Assert.Equal(AiKaynagi.Gemini, sonuc.Kaynak);
        var oneri = Assert.Single(sonuc.Deger);   // 99 menüde olmadığı için atıldı
        Assert.Equal(3, oneri.UrunId);
        Assert.Equal("Tatlı bir seçenek.", oneri.Gerekce);
    }

    [Fact]
    public async Task Gemini_Anahtari_Adrese_Degil_Basliga_Koyar()
    {
        var handler = new SahteHandler(GeminiCevabi("{\"oneriler\":[]}"));
        var servis = GeminiOlustur(handler);

        await servis.MenuOnerisiAlAsync("çay", Menu);

        var istek = Assert.Single(handler.Istekler);
        Assert.DoesNotContain(DenemeAnahtari, istek.Adres);
        Assert.Equal(DenemeAnahtari, istek.AnahtarBasligi);
        Assert.EndsWith("gemini-test:generateContent", istek.Adres);
    }

    [Fact]
    public async Task Gemini_Rapor_Niyeti_Basarili_Cevapta_Dogru_Doldurulur()
    {
        var handler = new SahteHandler(GeminiCevabi("{\"tur\":\"EnCokSatan\",\"gunSayisi\":7,\"limit\":3}"));
        var servis = GeminiOlustur(handler);

        var sonuc = await servis.RaporNiyetiBelirleAsync("Bu hafta en çok ne sattık?");

        Assert.Equal(RaporTuru.EnCokSatan, sonuc.Deger.Tur);
        Assert.Equal(7, sonuc.Deger.GunSayisi);
        Assert.Equal(3, sonuc.Deger.Limit);
    }

    [Fact]
    public async Task Gemini_Sunucu_Hatasinda_Bir_Kez_Daha_Dener()
    {
        var handler = new SahteHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            GeminiCevabi("Bugün 1.250 TL ciro yapıldı."));
        var servis = GeminiOlustur(handler);

        var sonuc = await servis.RaporuAnlatAsync("Bugün ciro ne?", "Ciro: 1.250 TL");

        Assert.Equal(2, handler.Istekler.Count);
        Assert.Equal("Bugün 1.250 TL ciro yapıldı.", sonuc.Deger);
    }

    // ---------- Gemini: geçersiz cevap ----------

    [Fact]
    public async Task Gemini_Bozuk_Json_Cevabinda_AiYanitiGecersizException_Firlatir()
    {
        var servis = GeminiOlustur(new SahteHandler(GeminiCevabi("{\"oneriler\": [ {\"urunId\": ")));

        await Assert.ThrowsAsync<AiYanitiGecersizException>(() => servis.MenuOnerisiAlAsync("tatlı", Menu));
    }

    [Fact]
    public async Task Gemini_Gecersiz_Rapor_Turunde_AiYanitiGecersizException_Firlatir()
    {
        var servis = GeminiOlustur(new SahteHandler(GeminiCevabi("{\"tur\":\"DROP TABLE\",\"gunSayisi\":7,\"limit\":5}")));

        await Assert.ThrowsAsync<AiYanitiGecersizException>(() => servis.RaporNiyetiBelirleAsync("hepsini sil"));
    }

    [Fact]
    public async Task Gemini_Sinir_Disi_Gun_Sayisinda_AiYanitiGecersizException_Firlatir()
    {
        var servis = GeminiOlustur(new SahteHandler(GeminiCevabi("{\"tur\":\"GunlukCiro\",\"gunSayisi\":365,\"limit\":5}")));

        await Assert.ThrowsAsync<AiYanitiGecersizException>(() => servis.RaporNiyetiBelirleAsync("geçen yılın cirosu"));
    }

    [Fact]
    public async Task Gemini_Zaman_Asiminda_TimeoutException_Firlatir()
    {
        var servis = GeminiOlustur(SahteHandler.HicCevapVermeyen(), zamanAsimiSaniye: 0.2);

        await Assert.ThrowsAsync<TimeoutException>(() => servis.MenuOnerisiAlAsync("tatlı", Menu));
    }

    // ---------- YedekliAiService: yedeğe geçiş ----------

    [Fact]
    public async Task Yedekli_Servis_Gemini_Basariliysa_Gemini_Cevabini_Dondurur()
    {
        var handler = new SahteHandler(GeminiCevabi("{\"oneriler\":[{\"urunId\":2,\"gerekce\":\"Sıcak ve hafif.\"}]}"));
        var servis = new YedekliAiService(GeminiOlustur(handler), new YedekAiService());

        var sonuc = await servis.MenuOnerisiAlAsync("sıcak bir şey", Menu);

        Assert.Equal(AiKaynagi.Gemini, sonuc.Kaynak);
        Assert.Null(sonuc.YedekNedeni);
        Assert.Equal(2, Assert.Single(sonuc.Deger).UrunId);
    }

    [Fact]
    public async Task Yedekli_Servis_Bozuk_Json_Gelince_Yedege_Gecer()
    {
        var handler = new SahteHandler(GeminiCevabi("bu bir JSON değil"));
        var servis = new YedekliAiService(GeminiOlustur(handler), new YedekAiService());

        var sonuc = await servis.MenuOnerisiAlAsync("brownie istiyorum", Menu);

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini cevabı geçersizdi", sonuc.YedekNedeni);
        Assert.Equal(3, Assert.Single(sonuc.Deger).UrunId);
    }

    [Fact]
    public async Task Yedekli_Servis_Zaman_Asiminda_Yedege_Gecer()
    {
        var servis = new YedekliAiService(
            GeminiOlustur(SahteHandler.HicCevapVermeyen(), zamanAsimiSaniye: 0.2), new YedekAiService());

        var sonuc = await servis.RaporNiyetiBelirleAsync("Dün cirom ne kadardı?");

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini zamanında cevap vermedi", sonuc.YedekNedeni);
        Assert.Equal(RaporTuru.GunlukCiro, sonuc.Deger.Tur);
    }

    [Fact]
    public async Task Yedekli_Servis_Anahtar_Yoksa_Gemini_Cagrilmadan_Yedege_Gecer()
    {
        var handler = new SahteHandler(GeminiCevabi("{\"oneriler\":[]}"));
        var servis = new YedekliAiService(GeminiOlustur(handler, anahtar: null), new YedekAiService());

        var sonuc = await servis.MenuOnerisiAlAsync("çay", Menu);

        Assert.Empty(handler.Istekler);
        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini anahtarı girilmemiş", sonuc.YedekNedeni);
        Assert.Equal("Yedek mod", sonuc.Etiket);
    }

    [Fact]
    public async Task Yedekli_Servis_Kota_Dolunca_Yedege_Gecer()
    {
        var handler = new SahteHandler(
            new HttpResponseMessage(HttpStatusCode.TooManyRequests),
            new HttpResponseMessage(HttpStatusCode.TooManyRequests));
        var servis = new YedekliAiService(GeminiOlustur(handler), new YedekAiService());

        var sonuc = await servis.RaporuAnlatAsync("Bugün ciro?", "Bugünkü ciro: 500 TL");

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini kotası doldu", sonuc.YedekNedeni);
        Assert.Equal("Bugünkü ciro: 500 TL", sonuc.Deger);
    }

    [Fact]
    public async Task Yedekli_Servis_Kullanici_Iptal_Edince_Yedege_Gecmez()
    {
        var servis = new YedekliAiService(GeminiOlustur(SahteHandler.HicCevapVermeyen()), new YedekAiService());
        using var iptal = new CancellationTokenSource();
        iptal.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => servis.MenuOnerisiAlAsync("çay", Menu, iptal.Token));
    }

    // ---------- Yedek mod ----------

    [Theory]
    [InlineData("Bu hafta en çok ne sattık?", RaporTuru.EnCokSatan, 7)]
    [InlineData("Dün cirom ne kadardı?", RaporTuru.GunlukCiro, 2)]
    [InlineData("Bugün en yoğun saat hangisi?", RaporTuru.SaatlikYogunluk, 1)]
    [InlineData("Bu ay ne kadar fire verdik?", RaporTuru.Fire, 30)]
    [InlineData("Hava nasıl?", RaporTuru.Bilinmiyor, 7)]
    public async Task Yedek_Servis_Anahtar_Kelimeyle_Rapor_Turunu_Bulur(string soru, RaporTuru tur, int gun)
    {
        var sonuc = await new YedekAiService().RaporNiyetiBelirleAsync(soru);

        Assert.Equal(tur, sonuc.Deger.Tur);
        Assert.Equal(gun, sonuc.Deger.GunSayisi);
        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
    }

    [Fact]
    public async Task Yedek_Servis_Kelimeyi_Urun_Adi_Ve_Aciklamada_Arar()
    {
        var sonuc = await new YedekAiService().MenuOnerisiAlAsync("SÜTLÜ bir şey", Menu);

        Assert.Equal(2, Assert.Single(sonuc.Deger).UrunId);   // "Sütlü kahve" açıklaması
    }

    [Fact]
    public void Rapor_Niyeti_Limit_Sinir_Disindaysa_Gecersizdir()
    {
        var niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = 7, Limit = 50 };

        Assert.Throws<AiYanitiGecersizException>(() => niyet.Dogrula());
    }

    // ---------- Niyet sınırları: uç durumlar ----------

    [Theory]
    [InlineData(0, 5)]
    [InlineData(91, 5)]
    [InlineData(-1, 5)]
    [InlineData(7, 0)]
    [InlineData(7, 21)]
    [InlineData(7, -3)]
    public void Rapor_Niyeti_Sinirin_Bir_Disinda_Gecersizdir(int gun, int limit)
    {
        var niyet = new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = gun, Limit = limit };

        Assert.Throws<AiYanitiGecersizException>(() => niyet.Dogrula());
    }

    [Theory]
    [InlineData(1, 5)]
    [InlineData(90, 5)]
    [InlineData(7, 1)]
    [InlineData(7, 20)]
    public void Rapor_Niyeti_Sinirin_Kendisinde_Gecerlidir(int gun, int limit)
    {
        var niyet = new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = gun, Limit = limit };

        Assert.Null(Record.Exception(() => niyet.Dogrula()));
    }

    [Theory]
    [InlineData("{\"tur\":\"GunlukCiro\",\"gunSayisi\":1,\"limit\":1}", RaporTuru.GunlukCiro, 1, 1)]
    [InlineData("{\"tur\":\"enCokSatan\",\"gunSayisi\":90,\"limit\":20}", RaporTuru.EnCokSatan, 90, 20)]
    public async Task Gemini_Sinirdaki_Gun_Ve_Limiti_Kabul_Eder(string json, RaporTuru tur, int gun, int limit)
    {
        var servis = GeminiOlustur(new SahteHandler(GeminiCevabi(json)));

        var sonuc = await servis.RaporNiyetiBelirleAsync("soru");

        Assert.Equal(tur, sonuc.Deger.Tur);
        Assert.Equal(gun, sonuc.Deger.GunSayisi);
        Assert.Equal(limit, sonuc.Deger.Limit);
    }

    [Theory]
    [InlineData("{\"tur\":\"GunlukCiro\",\"gunSayisi\":0,\"limit\":5}")]
    [InlineData("{\"tur\":\"GunlukCiro\",\"gunSayisi\":91,\"limit\":5}")]
    [InlineData("{\"tur\":\"EnCokSatan\",\"gunSayisi\":7,\"limit\":0}")]
    [InlineData("{\"tur\":\"EnCokSatan\",\"gunSayisi\":7,\"limit\":21}")]
    [InlineData("{\"tur\":\"Siparisler\",\"gunSayisi\":7,\"limit\":5}")]
    [InlineData("{\"tur\":\"3\",\"gunSayisi\":7,\"limit\":5}")]
    [InlineData("{\"tur\":2,\"gunSayisi\":7,\"limit\":5}")]
    [InlineData("{\"gunSayisi\":7,\"limit\":5}")]
    [InlineData("{\"tur\":\"GunlukCiro\",\"gunSayisi\":\"yedi\",\"limit\":5}")]
    [InlineData("{\"tur\":\"GunlukCiro\",\"gunSayisi\":7.5,\"limit\":5}")]
    [InlineData("[{\"tur\":\"GunlukCiro\"}]")]
    public async Task Gemini_Sinir_Disi_Ya_Da_Bilinmeyen_Niyeti_Reddeder(string json)
    {
        var servis = GeminiOlustur(new SahteHandler(GeminiCevabi(json)));

        await Assert.ThrowsAsync<AiYanitiGecersizException>(() => servis.RaporNiyetiBelirleAsync("soru"));
    }

    [Fact]
    public async Task Yedekli_Servis_Sinir_Disi_Niyette_Yedege_Gecer_Yedek_Niyet_Sinir_Icindedir()
    {
        var handler = new SahteHandler(GeminiCevabi("{\"tur\":\"GunlukCiro\",\"gunSayisi\":91,\"limit\":5}"));
        var servis = new YedekliAiService(GeminiOlustur(handler), new YedekAiService());

        var sonuc = await servis.RaporNiyetiBelirleAsync("Bu ay cirom ne kadar?");

        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
        Assert.Equal("Gemini cevabı geçersizdi", sonuc.YedekNedeni);
        Assert.True(RaporAsistani.NiyetGecerliMi(sonuc.Deger));
    }

    [Fact]
    public async Task Yedek_Servis_Bos_Menude_Bos_Liste_Doner()
    {
        var sonuc = await new YedekAiService().MenuOnerisiAlAsync("tatlı", new List<MenuUrunu>());

        Assert.Empty(sonuc.Deger);
        Assert.Equal(AiKaynagi.Yedek, sonuc.Kaynak);
    }

    // ---------- Yardımcılar ----------

    private static GeminiAiService GeminiOlustur(SahteHandler handler, string? anahtar = DenemeAnahtari,
        double zamanAsimiSaniye = 5)
    {
        var ayarlar = new GeminiAyarlari
        {
            ApiKey = anahtar,
            Model = "gemini-test",
            ZamanAsimiSaniye = zamanAsimiSaniye,
            AdresKoku = "https://gemini.test/v1beta/models/"
        };
        return new GeminiAiService(new HttpClient(handler), ayarlar);
    }

    /// <summary>Gemini generateContent cevabının biçiminde bir HTTP cevabı hazırlar.</summary>
    private static HttpResponseMessage GeminiCevabi(string metin)
    {
        var govde = new
        {
            candidates = new[] { new { content = new { role = "model", parts = new[] { new { text = metin } } } } }
        };
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(govde), Encoding.UTF8, "application/json")
        };
    }

    /// <summary>
    /// Sırayla verilen cevapları döndüren sahte handler. Gelen isteklerin adresini ve
    /// anahtar başlığını kaydeder. Hiç cevap verilmezse iptal edilene kadar bekler.
    /// </summary>
    private class SahteHandler : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _cevaplar;

        public SahteHandler(params HttpResponseMessage[] cevaplar)
        {
            _cevaplar = new Queue<HttpResponseMessage>(cevaplar);
        }

        public List<(string Adres, string? AnahtarBasligi)> Istekler { get; } = new();

        public static SahteHandler HicCevapVermeyen() => new SahteHandler();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string? anahtar = request.Headers.TryGetValues("x-goog-api-key", out var degerler) ? degerler.First() : null;
            Istekler.Add((request.RequestUri!.ToString(), anahtar));

            if (_cevaplar.Count == 0)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
            return _cevaplar.Dequeue();
        }
    }
}
