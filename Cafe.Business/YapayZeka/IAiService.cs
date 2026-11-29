namespace Cafe.Business.YapayZeka;

/// <summary>
/// Yapay zeka özelliklerinin ortak arayüzü. Gemini, yedek mod ve ikisini birleştiren
/// YedekliAiService bu arayüzü uygular; ekranlar hangisinin çalıştığını bilmek zorunda değildir.
/// </summary>
public interface IAiService
{
    /// <summary>İsteğe uygun en fazla 3 ürün önerir. Yalnızca verilen menüdeki ürünler döner.</summary>
    Task<AiSonucu<List<MenuOnerisi>>> MenuOnerisiAlAsync(string istek, IReadOnlyList<MenuUrunu> menu,
        CancellationToken iptal = default);

    /// <summary>Rapor sorusunu rapor türü, gün sayısı ve limite çevirir.</summary>
    Task<AiSonucu<RaporNiyeti>> RaporNiyetiBelirleAsync(string soru, CancellationToken iptal = default);

    /// <summary>Kodun hesapladığı rapor sonucunu kısa bir Türkçe cümleyle anlatır.</summary>
    Task<AiSonucu<string>> RaporuAnlatAsync(string soru, string hesaplananSonuc, CancellationToken iptal = default);
}
