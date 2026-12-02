using System.Globalization;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// İnternet bağlantısı ya da Gemini anahtarı yokken devreye giren basit mod.
/// Yapay zeka değildir: istekteki kelimeleri ürün adı, kategori ve açıklamada arar,
/// rapor sorusunu anahtar kelimelerle eşler.
/// </summary>
public class YedekAiService : IAiService
{
    private const int EnFazlaOneri = 3;
    private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");
    private static readonly HashSet<string> AnlamsizKelimeler = new HashSet<string>
    {
        "bir", "şey", "ile", "için", "gibi", "olan", "olsun", "istiyorum", "var", "mı", "mi"
    };

    public Task<AiSonucu<List<MenuOnerisi>>> MenuOnerisiAlAsync(string istek, IReadOnlyList<MenuUrunu> menu,
        CancellationToken iptal = default)
    {
        // "ve", "bu" gibi 3 harften kısa kelimeler ve anlam taşımayan sık kelimeler aramaya katılmaz.
        var kelimeler = Kelimeler(istek).Where(k => k.Length > 2 && !AnlamsizKelimeler.Contains(k)).ToList();

        var oneriler = new List<MenuOnerisi>();
        foreach (var urun in menu)
        {
            string metin = Kucult(urun.Ad + " " + urun.Kategori + " " + urun.Aciklama);
            string? bulunan = kelimeler.FirstOrDefault(k => metin.Contains(k));
            if (bulunan == null)
                continue;

            oneriler.Add(new MenuOnerisi { UrunId = urun.Id, Gerekce = $"\"{bulunan}\" kelimesiyle eşleşti." });
            if (oneriler.Count == EnFazlaOneri)
                break;
        }

        return Task.FromResult(new AiSonucu<List<MenuOnerisi>>(oneriler, AiKaynagi.Yedek));
    }

    public Task<AiSonucu<RaporNiyeti>> RaporNiyetiBelirleAsync(string soru, CancellationToken iptal = default)
    {
        string s = Kucult(soru);
        var kelimeler = Kelimeler(soru);
        var niyet = new RaporNiyeti();

        // Daha belirgin kelimeler önce bakılır: "en çok satış yapan personel" personel sorusudur,
        // "en çok fire" fire sorusudur, "en çok hangi saatte" saat sorusudur; "en çok" tek başına
        // en çok satan ürün demektir, bu yüzden en son ona bakılır.
        if (s.Contains("personel") || s.Contains("garson"))
            niyet.Tur = RaporTuru.PersonelSatisi;
        else if (s.Contains("fire"))
            niyet.Tur = RaporTuru.Fire;
        else if (s.Contains("stok"))
            niyet.Tur = RaporTuru.KritikStok;
        else if (s.Contains("yoğun") || s.Contains("saat"))
            niyet.Tur = RaporTuru.SaatlikYogunluk;
        else if (s.Contains("ciro") || s.Contains("kazan"))
            niyet.Tur = RaporTuru.GunlukCiro;
        else if (s.Contains("en çok") || s.Contains("çok sat"))
            niyet.Tur = RaporTuru.EnCokSatan;

        // Gün sayısı bugün dahil sayılır: "dün" sorusu dünü de içine alsın diye 2 gün.
        if (s.Contains("bugün"))
            niyet.GunSayisi = 1;
        else if (s.Contains("dün"))
            niyet.GunSayisi = 2;
        else if (kelimeler.Any(k => k == "ay" || k == "ayın" || k == "ayda" || k == "aylık"))
            niyet.GunSayisi = 30;
        else
            niyet.GunSayisi = 7;

        return Task.FromResult(new AiSonucu<RaporNiyeti>(niyet, AiKaynagi.Yedek));
    }

    public Task<AiSonucu<string>> RaporuAnlatAsync(string soru, string hesaplananSonuc, CancellationToken iptal = default)
    {
        // Yedek modda yorum yapılmaz; kodun hazırladığı sonuç olduğu gibi gösterilir.
        return Task.FromResult(new AiSonucu<string>(hesaplananSonuc.Trim(), AiKaynagi.Yedek));
    }

    private static string Kucult(string? metin) => (metin ?? string.Empty).ToLower(Turkce);

    private static string[] Kelimeler(string? metin) =>
        Kucult(metin).Split(new[] { ' ', ',', '.', '?', '!' }, StringSplitOptions.RemoveEmptyEntries);
}
