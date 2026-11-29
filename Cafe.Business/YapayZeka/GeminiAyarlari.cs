namespace Cafe.Business.YapayZeka;

/// <summary>
/// Gemini bağlantı ayarları. Model ve zaman aşımı appsettings.json'dan,
/// API anahtarı yalnızca user-secrets'tan (Gemini:ApiKey) gelir.
/// </summary>
public class GeminiAyarlari
{
    public string? ApiKey { get; set; }

    public string Model { get; set; } = "gemini-3.5-flash-lite";

    /// <summary>Bir çağrı için en fazla bekleme süresi (saniye).</summary>
    public double ZamanAsimiSaniye { get; set; } = 10;

    public string AdresKoku { get; set; } = "https://generativelanguage.googleapis.com/v1beta/models/";

    public bool AnahtarVar => !string.IsNullOrWhiteSpace(ApiKey);
}
