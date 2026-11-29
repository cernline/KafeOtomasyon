using System.Net.Http;
using Cafe.Business;
using Cafe.Business.YapayZeka;
using Cafe.Data;
using Microsoft.Extensions.Configuration;

namespace Cafe.UI;

/// <summary>
/// Uygulama genelinde kullanılan ayarlar ve veritabanı bağlamı.
/// Açılışta bir kez hazırlanır, formlar buradan kullanır.
/// </summary>
public static class Uygulama
{
    public static IConfiguration Ayarlar { get; private set; } = null!;

    public static KafeAyarlari KafeAyarlari { get; private set; } = null!;

    /// <summary>Gemini API anahtarı user-secrets'tan okunur; girilmemişse null.</summary>
    public static string? GeminiAnahtari => Ayarlar["Gemini:ApiKey"];

    /// <summary>
    /// Ekranların kullandığı yapay zeka servisi: önce Gemini, olmazsa yedek mod.
    /// Anahtar girilmemişse uygulama yine açılır, cevaplar yedek moddan gelir.
    /// </summary>
    public static IAiService AiServisi { get; private set; } = null!;

    // HttpClient her çağrıda yeniden oluşturulmaz, uygulama boyunca tek örnek kullanılır.
    private static readonly HttpClient Http = new HttpClient();

    /// <summary>Ayarları okur ve veritabanını hazırlar (yoksa oluşturur, seed yükler).</summary>
    public static void Baslat()
    {
        // WinForms'ta ayar dosyası kendiliğinden okunmaz, burada elle yükleniyor.
        // API anahtarı repoya girmesin diye user-secrets'ta tutuluyor.
        Ayarlar = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddUserSecrets(typeof(Uygulama).Assembly, optional: true)
            .Build();

        KafeAyarlari = new KafeAyarlari();
        Ayarlar.GetSection("Kafe").Bind(KafeAyarlari);

        // Model ve zaman aşımı appsettings.json'dan, anahtar user-secrets'tan aynı bölüme gelir.
        var geminiAyarlari = new GeminiAyarlari();
        Ayarlar.GetSection("Gemini").Bind(geminiAyarlari);
        AiServisi = new YedekliAiService(new GeminiAiService(Http, geminiAyarlari), new YedekAiService());

        using var context = VeritabaniHazirlayici.ContextOlustur();
        VeritabaniHazirlayici.Hazirla(context);
    }

    /// <summary>Her form kendi işi için yeni bir bağlam alır, iş bitince kapatır.</summary>
    public static CafeDbContext YeniContext() => VeritabaniHazirlayici.ContextOlustur();
}
