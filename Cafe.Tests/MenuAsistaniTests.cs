using Cafe.Business.YapayZeka;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

/// <summary>
/// Menü asistanının doğrulama kuralları: yapay zekanın cevabına güvenilmez,
/// menüde olmayan ürün atılır, alerjen filtresi kodda yapılır.
/// </summary>
public class MenuAsistaniTests
{
    private static readonly int[] MenuIdleri = { 1, 2, 3 };

    // ---------- Cevabın çözümlenmesi ----------

    [Fact]
    public void Cozumleyici_Menude_Olmayan_Urunu_Atar()
    {
        var oneriler = MenuOnerisiCozumleyici.Coz(
            "{\"oneriler\":[{\"urunId\":42,\"gerekce\":\"Uydurma\"},{\"urunId\":2,\"gerekce\":\"Uygun.\"}]}", MenuIdleri);

        var oneri = Assert.Single(oneriler);
        Assert.Equal(2, oneri.UrunId);
        Assert.Equal("Uygun.", oneri.Gerekce);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Cozumleyici_Bos_Cevapta_Gecersiz_Yanit_Firlatir(string? metin)
    {
        Assert.Throws<AiYanitiGecersizException>(() => MenuOnerisiCozumleyici.Coz(metin, MenuIdleri));
    }

    [Theory]
    [InlineData("{\"oneriler\":[{\"urunId\":1,")]
    [InlineData("Size latte öneririm.")]
    [InlineData("{\"baska\":[]}")]
    [InlineData("[1,2,3]")]
    public void Cozumleyici_Bozuk_Json_Ya_Da_Yanlis_Bicimde_Gecersiz_Yanit_Firlatir(string metin)
    {
        Assert.Throws<AiYanitiGecersizException>(() => MenuOnerisiCozumleyici.Coz(metin, MenuIdleri));
    }

    [Fact]
    public void Cozumleyici_Bos_Liste_Hata_Degildir()
    {
        var oneriler = MenuOnerisiCozumleyici.Coz("{\"oneriler\":[]}", MenuIdleri);

        Assert.Empty(oneriler);
    }

    [Fact]
    public void Cozumleyici_Tekrari_Ve_Sayi_Olmayan_Idyi_Atar_En_Fazla_Uc_Oneri_Birakir()
    {
        string metin = "```json\n{\"oneriler\":[{\"urunId\":1},{\"urunId\":1},{\"urunId\":\"iki\"}," +
                       "{\"urunId\":2},{\"urunId\":3},{\"urunId\":4}]}\n```";
        var oneriler = MenuOnerisiCozumleyici.Coz(metin, new[] { 1, 2, 3, 4 });

        Assert.Equal(new[] { 1, 2, 3 }, oneriler.Select(o => o.UrunId));
        Assert.All(oneriler, o => Assert.Equal(string.Empty, o.Gerekce));
    }

    // ---------- Asistan: veritabanı ve sahte servisle ----------

    [Fact]
    public async Task Asistan_Isaretli_Alerjeni_Iceren_Urunu_Yapay_Zekaya_Gondermez()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var ai = new SahteAiService();
        var asistan = new MenuAsistani(db.Context, ai);

        await asistan.OneriAlAsync("tatlı bir şey", Alerjen.Sut);

        Assert.NotNull(ai.GonderilenMenu);
        Assert.DoesNotContain(ai.GonderilenMenu!, u => u.Ad == "Latte" || u.Ad == "Brownie" || u.Ad == "Cheesecake");
        Assert.Contains(ai.GonderilenMenu!, u => u.Ad == "Meyve Tabağı");
        Assert.All(ai.GonderilenMenu!, u => Assert.DoesNotContain("Süt", u.Alerjenler));
    }

    [Fact]
    public async Task Asistan_Sutsuz_Yazilinca_Onay_Kutusu_Olmasa_Da_Sutlu_Urunleri_Eler()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var ai = new SahteAiService();
        var asistan = new MenuAsistani(db.Context, ai);

        await asistan.OneriAlAsync("Sütsüz, tatlı bir şey", Alerjen.Yok);

        Assert.DoesNotContain(ai.GonderilenMenu!, u => u.Ad == "Latte" || u.Ad == "Brownie");
    }

    [Fact]
    public async Task Asistan_Menude_Olmayan_Ve_Elenen_Urunu_Ekrana_Cikarmaz()
    {
        using var db = new TestVeritabani(seedYukle: true);
        int brownieId = db.Context.Urunler.First(u => u.Ad == "Brownie").Id;
        int meyveId = db.Context.Urunler.First(u => u.Ad == "Meyve Tabağı").Id;
        var ai = new SahteAiService
        {
            // Brownie sütlü olduğu için menüye hiç gönderilmedi; yine de gelirse atılmalı.
            Cevap = new List<MenuOnerisi>
            {
                new MenuOnerisi { UrunId = 9999, Gerekce = "Uydurma ürün" },
                new MenuOnerisi { UrunId = brownieId, Gerekce = "Çikolatalı" },
                new MenuOnerisi { UrunId = meyveId, Gerekce = "Hafif bir tatlı." }
            }
        };
        var asistan = new MenuAsistani(db.Context, ai);

        var sonuc = await asistan.OneriAlAsync("tatlı", Alerjen.Sut);

        var oneri = Assert.Single(sonuc.Oneriler);
        Assert.Equal(meyveId, oneri.UrunId);
        Assert.Equal("Meyve Tabağı", oneri.Ad);
        Assert.Equal(135m, oneri.Fiyat);
        Assert.Equal(Alerjen.Yok, oneri.Alerjenler);
    }

    [Fact]
    public async Task Asistan_Alerjeni_Yapay_Zekadan_Degil_Veritabanindan_Doldurur()
    {
        using var db = new TestVeritabani(seedYukle: true);
        int latteId = db.Context.Urunler.First(u => u.Ad == "Latte").Id;
        var ai = new SahteAiService
        {
            Cevap = new List<MenuOnerisi> { new MenuOnerisi { UrunId = latteId, Gerekce = "Süt içermez." } }
        };
        var asistan = new MenuAsistani(db.Context, ai);

        var sonuc = await asistan.OneriAlAsync("kahve", Alerjen.Yok);

        var oneri = Assert.Single(sonuc.Oneriler);
        Assert.Equal(Alerjen.Sut, oneri.Alerjenler);
        Assert.Equal("Süt", MenuAsistani.AlerjenYazisi(oneri.Alerjenler));
    }

    [Fact]
    public async Task Asistan_Yedek_Kaynagi_Ve_Nedeni_Ekrana_Tasir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var ai = new SahteAiService { Kaynak = AiKaynagi.Yedek, YedekNedeni = "anahtar yok" };
        var asistan = new MenuAsistani(db.Context, ai);

        var sonuc = await asistan.OneriAlAsync("çay", Alerjen.Yok);

        Assert.True(sonuc.YedekMod);
        Assert.Equal("anahtar yok", sonuc.YedekNedeni);
    }

    [Fact]
    public async Task Asistan_Bos_Istekte_Hata_Verir_Yapay_Zekaya_Gitmez()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var ai = new SahteAiService();
        var asistan = new MenuAsistani(db.Context, ai);

        await Assert.ThrowsAsync<ArgumentException>(() => asistan.OneriAlAsync("  ", Alerjen.Yok));
        Assert.Null(ai.GonderilenMenu);
    }

    [Fact]
    public async Task Asistan_Butun_Urunler_Elenirse_Yapay_Zekaya_Sormadan_Bos_Doner()
    {
        using var db = new TestVeritabani(seedYukle: true);
        foreach (var urun in db.Context.Urunler)
            urun.Aktif = false;
        db.Context.SaveChanges();
        var ai = new SahteAiService();
        var asistan = new MenuAsistani(db.Context, ai);

        var sonuc = await asistan.OneriAlAsync("tatlı", Alerjen.Yok);

        Assert.Empty(sonuc.Oneriler);
        Assert.Null(sonuc.Kaynak);
        Assert.Null(ai.GonderilenMenu);
    }

    [Fact]
    public void Dogrula_Bos_Cevapta_Bos_Liste_Doner()
    {
        Assert.Empty(MenuAsistani.Dogrula(null, new List<Urun>()));
        Assert.Empty(MenuAsistani.Dogrula(new List<MenuOnerisi>(), new List<Urun>()));
    }

    [Fact]
    public void Istekten_Alerjenler_Turkce_Kelimeleri_Tanir()
    {
        Assert.Equal(Alerjen.Sut | Alerjen.Gluten, MenuAsistani.IstektenAlerjenler("SÜTSÜZ ve glutensiz"));
        Assert.Equal(Alerjen.Yok, MenuAsistani.IstektenAlerjenler("sütlü bir kahve"));
    }

    // ---------- Uç durumlar ----------

    [Fact]
    public async Task Asistan_Yapay_Zeka_Bos_Liste_Donerse_Oneri_Yok_Ama_Kaynak_Bellidir()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var ai = new SahteAiService();
        var asistan = new MenuAsistani(db.Context, ai);

        var sonuc = await asistan.OneriAlAsync("pizza", Alerjen.Yok);

        // Ürün elenmediği için soruldu; boş cevap "uygun ürün yok" durumundan kaynağıyla ayrılır.
        Assert.NotNull(ai.GonderilenMenu);
        Assert.Empty(sonuc.Oneriler);
        Assert.Equal(AiKaynagi.Gemini, sonuc.Kaynak);
        Assert.False(sonuc.YedekMod);
    }

    [Fact]
    public void Dogrula_Bos_Elemani_Ve_Menude_Olmayan_Idleri_Atar()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var menu = db.Context.Urunler.Where(u => u.Ad == "Çay").ToList();
        var oneriler = new List<MenuOnerisi>
        {
            null!,
            new MenuOnerisi { UrunId = 0 },
            new MenuOnerisi { UrunId = -1 },
            new MenuOnerisi { UrunId = 9999 }
        };

        Assert.Empty(MenuAsistani.Dogrula(oneriler, menu));
    }

    [Fact]
    public void Dogrula_Gerekcedeki_Bosluklari_Temizler()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var menu = db.Context.Urunler.Where(u => u.Ad == "Çay").ToList();
        var oneriler = new List<MenuOnerisi> { new MenuOnerisi { UrunId = menu[0].Id, Gerekce = "  Sıcak ve hafif.  " } };

        var oneri = Assert.Single(MenuAsistani.Dogrula(oneriler, menu));

        Assert.Equal("Sıcak ve hafif.", oneri.Gerekce);
    }

    [Fact]
    public async Task Asistan_Onay_Kutusu_Ve_Istekteki_Alerjeni_Birlikte_Uygular()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var ai = new SahteAiService();
        var asistan = new MenuAsistani(db.Context, ai);

        // Kutuda Gluten işaretli, istekte "sütsüz" yazıyor: ikisi birden elenmeli.
        await asistan.OneriAlAsync("sütsüz bir şey", Alerjen.Gluten);

        Assert.DoesNotContain(ai.GonderilenMenu!, u => u.Ad == "Latte");            // yalnızca süt
        Assert.DoesNotContain(ai.GonderilenMenu!, u => u.Ad == "Tavuklu Sandviç");  // yalnızca gluten
        Assert.DoesNotContain(ai.GonderilenMenu!, u => u.Ad == "Kaşarlı Tost");     // ikisi birden
        Assert.Contains(ai.GonderilenMenu!, u => u.Ad == "Meyve Tabağı");
    }

    [Fact]
    public async Task Asistan_Birden_Cok_Alerjenli_Urunu_Tek_Alerjen_Cakisinca_Eler()
    {
        using var db = new TestVeritabani(seedYukle: true);
        var ai = new SahteAiService();
        var asistan = new MenuAsistani(db.Context, ai);

        await asistan.OneriAlAsync("tatlı", Alerjen.Kuruyemis);

        // Brownie'de dört alerjen var, yalnızca kuruyemiş çakışıyor; yine de gönderilmez.
        Assert.DoesNotContain(ai.GonderilenMenu!, u => u.Ad == "Brownie");
        Assert.Contains(ai.GonderilenMenu!, u => u.Ad == "Cheesecake");
    }

    [Fact]
    public async Task Asistan_Istekte_Yazan_Alerjeni_Iceren_Oneriyi_Yapay_Zeka_Gonderse_De_Atar()
    {
        using var db = new TestVeritabani(seedYukle: true);
        int latteId = db.Context.Urunler.First(u => u.Ad == "Latte").Id;
        int americanoId = db.Context.Urunler.First(u => u.Ad == "Americano").Id;
        var ai = new SahteAiService
        {
            Cevap = new List<MenuOnerisi>
            {
                new MenuOnerisi { UrunId = latteId, Gerekce = "Kremalı." },
                new MenuOnerisi { UrunId = americanoId, Gerekce = "Sütsüz kahve." }
            }
        };
        var asistan = new MenuAsistani(db.Context, ai);

        var sonuc = await asistan.OneriAlAsync("sütsüz bir kahve", Alerjen.Yok);

        var oneri = Assert.Single(sonuc.Oneriler);
        Assert.Equal(americanoId, oneri.UrunId);
    }

    [Theory]
    [InlineData("GLUTENSİZ olsun", Alerjen.Gluten)]
    [InlineData("Fındıksız bir tatlı", Alerjen.Kuruyemis)]
    [InlineData("cevizsiz ve yumurtasız", Alerjen.Kuruyemis | Alerjen.Yumurta)]
    [InlineData("", Alerjen.Yok)]
    [InlineData(null, Alerjen.Yok)]
    public void Istekten_Alerjenler_Uc_Durumlari_Tanir(string? istek, Alerjen beklenen)
    {
        Assert.Equal(beklenen, MenuAsistani.IstektenAlerjenler(istek));
    }

    /// <summary>Gönderilen menüyü saklayan, istenen cevabı veren sahte servis.</summary>
    private class SahteAiService : IAiService
    {
        public List<MenuOnerisi> Cevap { get; set; } = new List<MenuOnerisi>();
        public AiKaynagi Kaynak { get; set; } = AiKaynagi.Gemini;
        public string? YedekNedeni { get; set; }
        public IReadOnlyList<MenuUrunu>? GonderilenMenu { get; private set; }

        public Task<AiSonucu<List<MenuOnerisi>>> MenuOnerisiAlAsync(string istek, IReadOnlyList<MenuUrunu> menu,
            CancellationToken iptal = default)
        {
            GonderilenMenu = menu;
            return Task.FromResult(new AiSonucu<List<MenuOnerisi>>(Cevap, Kaynak, YedekNedeni));
        }

        public Task<AiSonucu<RaporNiyeti>> RaporNiyetiBelirleAsync(string soru, CancellationToken iptal = default) =>
            throw new NotSupportedException();

        public Task<AiSonucu<string>> RaporuAnlatAsync(string soru, string hesaplananSonuc, CancellationToken iptal = default) =>
            throw new NotSupportedException();
    }
}
