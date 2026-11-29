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
