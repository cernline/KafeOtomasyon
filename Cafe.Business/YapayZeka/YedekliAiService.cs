using System.Net;
using Cafe.Models.Exceptions;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// Asıl servisi (Gemini) saran decorator. Önce asıl servisi dener; anahtar yoksa, bağlantı
/// kurulamazsa, süre dolarsa ya da cevap geçersizse aynı isteği yedek servise yönlendirir.
/// Dönen sonuçta hangi servisin cevap verdiği ve yedeğe geçme nedeni yazar.
/// </summary>
public class YedekliAiService : IAiService
{
    private readonly IAiService _asil;
    private readonly IAiService _yedek;

    public YedekliAiService(IAiService asil, IAiService yedek)
    {
        _asil = asil;
        _yedek = yedek;
    }

    public Task<AiSonucu<List<MenuOnerisi>>> MenuOnerisiAlAsync(string istek, IReadOnlyList<MenuUrunu> menu,
        CancellationToken iptal = default) =>
        DeneAsync(s => s.MenuOnerisiAlAsync(istek, menu, iptal), iptal);

    public Task<AiSonucu<RaporNiyeti>> RaporNiyetiBelirleAsync(string soru, CancellationToken iptal = default) =>
        DeneAsync(s => s.RaporNiyetiBelirleAsync(soru, iptal), iptal);

    public Task<AiSonucu<string>> RaporuAnlatAsync(string soru, string hesaplananSonuc, CancellationToken iptal = default) =>
        DeneAsync(s => s.RaporuAnlatAsync(soru, hesaplananSonuc, iptal), iptal);

    /// <summary>İşlemi önce asıl serviste çalıştırır, hata olursa yedekte çalıştırır.</summary>
    private async Task<AiSonucu<T>> DeneAsync<T>(Func<IAiService, Task<AiSonucu<T>>> islem, CancellationToken iptal)
    {
        string neden;
        try
        {
            return await islem(_asil);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            // Kullanıcı vazgeçtiyse yedeğe de gidilmez.
            throw;
        }
        catch (Exception ex)
        {
            neden = NedenYaz(ex);
        }

        var sonuc = await islem(_yedek);
        return new AiSonucu<T>(sonuc.Deger, sonuc.Kaynak, neden);
    }

    /// <summary>Hatayı ekranda gösterilecek kısa bir nedene çevirir. Ayrıntı ve anahtar yazılmaz.</summary>
    private static string NedenYaz(Exception ex)
    {
        return ex switch
        {
            AiAnahtariYokException => "Gemini anahtarı girilmemiş",
            TimeoutException => "Gemini zamanında cevap vermedi",
            AiYanitiGecersizException => "Gemini cevabı geçersizdi",
            HttpRequestException { StatusCode: HttpStatusCode.TooManyRequests } => "Gemini kotası doldu",
            HttpRequestException => "Gemini'ye bağlanılamadı",
            _ => "Gemini kullanılamadı"
        };
    }
}
