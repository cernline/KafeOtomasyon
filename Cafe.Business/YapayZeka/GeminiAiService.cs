using System.Net;
using System.Text;
using System.Text.Json;
using Cafe.Models.Exceptions;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// Google Gemini'yi generateContent REST çağrısıyla kullanan servis.
/// Cevaplar doğrudan kullanılmaz: JSON çözümlenir, kurallara uymayan cevapta
/// AiYanitiGecersizException fırlatılır. İstek ve cevaplar hiçbir yere kaydedilmez.
/// </summary>
public class GeminiAiService : IAiService
{
    private const int EnFazlaOneri = 3;

    private readonly HttpClient _http;
    private readonly GeminiAyarlari _ayarlar;

    /// <param name="http">Uygulama boyunca tek örnek olarak kullanılan HttpClient.</param>
    public GeminiAiService(HttpClient http, GeminiAyarlari ayarlar)
    {
        _http = http;
        _ayarlar = ayarlar;
    }

    public async Task<AiSonucu<List<MenuOnerisi>>> MenuOnerisiAlAsync(string istek, IReadOnlyList<MenuUrunu> menu,
        CancellationToken iptal = default)
    {
        string metin = await CagirAsync(AiPrompts.MenuSistem, AiPrompts.MenuIstegi(istek, menu), jsonIste: true, iptal);

        var menudekiIdler = menu.Select(u => u.Id).ToHashSet();
        var oneriler = new List<MenuOnerisi>();

        try
        {
            using var belge = JsonDocument.Parse(JsonTemizle(metin));
            if (!belge.RootElement.TryGetProperty("oneriler", out var dizi) || dizi.ValueKind != JsonValueKind.Array)
                throw new AiYanitiGecersizException("Cevapta 'oneriler' listesi yok.");

            foreach (var oge in dizi.EnumerateArray())
            {
                if (!oge.TryGetProperty("urunId", out var idAlani) || !idAlani.TryGetInt32(out int urunId))
                    continue;

                // Menüde olmayan ya da daha önce önerilmiş ürün atılır.
                if (!menudekiIdler.Contains(urunId) || oneriler.Any(o => o.UrunId == urunId))
                    continue;

                string gerekce = oge.TryGetProperty("gerekce", out var g) && g.ValueKind == JsonValueKind.String
                    ? g.GetString()!.Trim()
                    : string.Empty;

                oneriler.Add(new MenuOnerisi { UrunId = urunId, Gerekce = gerekce });
                if (oneriler.Count == EnFazlaOneri)
                    break;
            }
        }
        catch (JsonException ex)
        {
            throw new AiYanitiGecersizException("Menü önerisi JSON olarak çözümlenemedi.", ex);
        }

        return new AiSonucu<List<MenuOnerisi>>(oneriler, AiKaynagi.Gemini);
    }

    public async Task<AiSonucu<RaporNiyeti>> RaporNiyetiBelirleAsync(string soru, CancellationToken iptal = default)
    {
        string metin = await CagirAsync(AiPrompts.RaporNiyetiSistem, AiPrompts.RaporNiyetiIstegi(soru), jsonIste: true, iptal);

        var niyet = new RaporNiyeti();
        try
        {
            using var belge = JsonDocument.Parse(JsonTemizle(metin));
            var kok = belge.RootElement;

            if (!kok.TryGetProperty("tur", out var turAlani) || turAlani.ValueKind != JsonValueKind.String)
                throw new AiYanitiGecersizException("Cevapta rapor türü yok.");

            // Yalnızca listedeki adlar kabul edilir ("3" gibi sayısal değerler de reddedilir).
            string? turAdi = Enum.GetNames<RaporTuru>()
                .FirstOrDefault(ad => string.Equals(ad, turAlani.GetString(), StringComparison.OrdinalIgnoreCase));
            if (turAdi == null)
                throw new AiYanitiGecersizException("Rapor türü listede yok.");
            niyet.Tur = Enum.Parse<RaporTuru>(turAdi);

            if (kok.TryGetProperty("gunSayisi", out var gun))
                niyet.GunSayisi = gun.TryGetInt32(out int g) ? g : throw new AiYanitiGecersizException("Gün sayısı sayı değil.");
            if (kok.TryGetProperty("limit", out var limit))
                niyet.Limit = limit.TryGetInt32(out int l) ? l : throw new AiYanitiGecersizException("Limit sayı değil.");
        }
        catch (JsonException ex)
        {
            throw new AiYanitiGecersizException("Rapor niyeti JSON olarak çözümlenemedi.", ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new AiYanitiGecersizException("Rapor niyeti beklenen biçimde değil.", ex);
        }

        niyet.Dogrula();
        return new AiSonucu<RaporNiyeti>(niyet, AiKaynagi.Gemini);
    }

    public async Task<AiSonucu<string>> RaporuAnlatAsync(string soru, string hesaplananSonuc, CancellationToken iptal = default)
    {
        string metin = await CagirAsync(AiPrompts.RaporAnlatSistem, AiPrompts.RaporAnlatIstegi(soru, hesaplananSonuc),
            jsonIste: false, iptal);

        if (string.IsNullOrWhiteSpace(metin))
            throw new AiYanitiGecersizException("Rapor özeti boş geldi.");

        return new AiSonucu<string>(metin.Trim(), AiKaynagi.Gemini);
    }

    /// <summary>
    /// Gemini'ye bir istek gönderir ve cevaptaki metni döndürür.
    /// 429 ve 5xx hatalarında bir kez daha dener. Süre dolarsa TimeoutException fırlatır.
    /// </summary>
    private async Task<string> CagirAsync(string sistemMetni, string kullaniciMetni, bool jsonIste, CancellationToken iptal)
    {
        if (!_ayarlar.AnahtarVar)
            throw new AiAnahtariYokException();

        using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sure.CancelAfter(TimeSpan.FromSeconds(_ayarlar.ZamanAsimiSaniye));

        try
        {
            for (int deneme = 1; ; deneme++)
            {
                using var istek = IstekOlustur(sistemMetni, kullaniciMetni, jsonIste);
                using var cevap = await _http.SendAsync(istek, sure.Token);

                bool tekrarDenenebilir = cevap.StatusCode == HttpStatusCode.TooManyRequests || (int)cevap.StatusCode >= 500;
                if (tekrarDenenebilir && deneme == 1)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(500), sure.Token);
                    continue;
                }

                if (!cevap.IsSuccessStatusCode)
                    throw new HttpRequestException($"Gemini hata kodu döndürdü: {(int)cevap.StatusCode}.", null, cevap.StatusCode);

                string govde = await cevap.Content.ReadAsStringAsync(sure.Token);
                return MetniCikar(govde);
            }
        }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            // Kullanıcı iptal etmediyse süre dolmuştur.
            throw new TimeoutException($"Gemini {_ayarlar.ZamanAsimiSaniye} saniye içinde cevap vermedi.");
        }
    }

    /// <summary>generateContent isteğini hazırlar. Anahtar adrese değil başlığa konur.</summary>
    private HttpRequestMessage IstekOlustur(string sistemMetni, string kullaniciMetni, bool jsonIste)
    {
        var uretimAyari = new Dictionary<string, object> { ["temperature"] = 0.2 };
        if (jsonIste)
            uretimAyari["responseMimeType"] = "application/json";

        var govde = new
        {
            systemInstruction = new { parts = new[] { new { text = sistemMetni } } },
            contents = new[] { new { role = "user", parts = new[] { new { text = kullaniciMetni } } } },
            generationConfig = uretimAyari
        };

        var istek = new HttpRequestMessage(HttpMethod.Post, _ayarlar.AdresKoku + _ayarlar.Model + ":generateContent")
        {
            Content = new StringContent(JsonSerializer.Serialize(govde), Encoding.UTF8, "application/json")
        };
        istek.Headers.Add("x-goog-api-key", _ayarlar.ApiKey);
        return istek;
    }

    /// <summary>Gemini cevabından candidates[0].content.parts[*].text alanlarını birleştirir.</summary>
    private static string MetniCikar(string govde)
    {
        try
        {
            using var belge = JsonDocument.Parse(govde);
            var parcalar = belge.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts");

            var sb = new StringBuilder();
            foreach (var parca in parcalar.EnumerateArray())
            {
                if (parca.TryGetProperty("text", out var yazi))
                    sb.Append(yazi.GetString());
            }

            if (sb.Length == 0)
                throw new AiYanitiGecersizException("Gemini cevabında metin yok.");
            return sb.ToString();
        }
        catch (Exception ex) when (ex is not AiYanitiGecersizException)
        {
            // Eksik alan, boş liste ya da bozuk JSON: hepsi geçersiz cevap sayılır.
            throw new AiYanitiGecersizException("Gemini cevabı beklenen biçimde değil.", ex);
        }
    }

    /// <summary>Model JSON'u ```json ... ``` içine koyarsa işaretleri atar.</summary>
    private static string JsonTemizle(string metin)
    {
        string t = metin.Trim();
        if (t.StartsWith("```"))
        {
            int ilkSatirSonu = t.IndexOf('\n');
            int son = t.LastIndexOf("```", StringComparison.Ordinal);
            if (ilkSatirSonu > 0 && son > ilkSatirSonu)
                t = t.Substring(ilkSatirSonu + 1, son - ilkSatirSonu - 1).Trim();
        }
        return t;
    }
}
