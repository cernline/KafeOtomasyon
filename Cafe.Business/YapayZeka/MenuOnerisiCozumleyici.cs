using System.Text.Json;
using Cafe.Models.Exceptions;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// Yapay zekanın menü önerisi cevabını (JSON metni) öneri listesine çevirir.
/// Cevaba güvenilmez: menüde olmayan ürün, tekrar eden ürün ve fazla öneri atılır.
/// Veritabanına ya da internete ihtiyaç duymadığı için ayrı test edilebilir.
/// </summary>
public static class MenuOnerisiCozumleyici
{
    /// <summary>Bir cevapta kabul edilen en fazla öneri sayısı.</summary>
    public const int EnFazlaOneri = 3;

    /// <summary>
    /// Beklenen biçim: {"oneriler":[{"urunId":12,"gerekce":"..."}]}.
    /// Boş cevap, bozuk JSON ya da "oneriler" listesi yoksa AiYanitiGecersizException fırlatılır.
    /// Liste boşsa hata değildir, boş liste döner (uygun ürün yok demektir).
    /// </summary>
    /// <param name="metin">Modelin döndürdüğü metin.</param>
    /// <param name="menudekiIdler">İsteğe gönderilen menüdeki ürün Id'leri.</param>
    public static List<MenuOnerisi> Coz(string? metin, IReadOnlyCollection<int> menudekiIdler)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new AiYanitiGecersizException("Menü önerisi cevabı boş geldi.");

        var oneriler = new List<MenuOnerisi>();
        try
        {
            using var belge = JsonDocument.Parse(JsonTemizle(metin));
            if (belge.RootElement.ValueKind != JsonValueKind.Object
                || !belge.RootElement.TryGetProperty("oneriler", out var dizi)
                || dizi.ValueKind != JsonValueKind.Array)
                throw new AiYanitiGecersizException("Cevapta 'oneriler' listesi yok.");

            foreach (var oge in dizi.EnumerateArray())
            {
                if (oge.ValueKind != JsonValueKind.Object
                    || !oge.TryGetProperty("urunId", out var idAlani)
                    || idAlani.ValueKind != JsonValueKind.Number   // "12" gibi metin gelirse TryGetInt32 hata fırlatır
                    || !idAlani.TryGetInt32(out int urunId))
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

        return oneriler;
    }

    /// <summary>Model JSON'u ```json ... ``` içine koyarsa işaretleri atar.</summary>
    public static string JsonTemizle(string metin)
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
