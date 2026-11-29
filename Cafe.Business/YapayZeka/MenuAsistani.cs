using System.Globalization;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// Sipariş ekranındaki menü asistanının iş kuralları. Yapay zekaya yalnızca aktif menü
/// gider; istenmeyen alerjenleri içeren ürünler kod tarafından önceden elenir ve hiç gönderilmez.
/// Gelen cevap tekrar menüyle karşılaştırılır, menüde olmayan ürün ekrana çıkmaz.
/// </summary>
public class MenuAsistani
{
    private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

    private readonly CafeDbContext _context;
    private readonly IAiService _ai;

    public MenuAsistani(CafeDbContext context, IAiService ai)
    {
        _context = context;
        _ai = ai;
    }

    /// <summary>
    /// İsteğe uygun en fazla 3 ürün önerir.
    /// </summary>
    /// <param name="istek">Kullanıcının yazdığı istek, örn. "sütsüz, tatlı bir şey".</param>
    /// <param name="haricAlerjenler">Ekranda işaretlenen, içermemesi istenen alerjenler.</param>
    public async Task<MenuAsistaniSonucu> OneriAlAsync(string istek, Alerjen haricAlerjenler,
        CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(istek))
            throw new ArgumentException("Ne istendiğini yazın.", nameof(istek));

        // "sütsüz" gibi kelimeler yazıldıysa onay kutusu işaretlenmemiş olsa da filtreye eklenir.
        Alerjen haric = haricAlerjenler | IstektenAlerjenler(istek);
        List<Urun> urunler = UygunUrunler(haric);
        if (urunler.Count == 0)
            return new MenuAsistaniSonucu(new List<MenuAsistaniOnerisi>(), null);

        var menu = urunler.Select(MenuUrununeCevir).ToList();
        AiSonucu<List<MenuOnerisi>> cevap = await _ai.MenuOnerisiAlAsync(istek.Trim(), menu, iptal);

        return new MenuAsistaniSonucu(Dogrula(cevap.Deger, urunler), cevap.Kaynak, cevap.YedekNedeni);
    }

    /// <summary>Aktif olan ve verilen alerjenlerden hiçbirini içermeyen ürünler.</summary>
    public List<Urun> UygunUrunler(Alerjen haricAlerjenler)
    {
        // Enum bayrağı SQL'e çevrilemeyebilir; ürün sayısı az olduğu için bellekte süzülüyor.
        return _context.Urunler
            .Include(u => u.Kategori)
            .Where(u => u.Aktif)
            .OrderBy(u => u.Id)
            .ToList()
            .Where(u => (u.Alerjenler & haricAlerjenler) == Alerjen.Yok)
            .ToList();
    }

    /// <summary>
    /// Yapay zekanın önerilerini menüyle karşılaştırır: menüde olmayan ve tekrar eden ürünü atar,
    /// en fazla 3 öneri bırakır. Ürün bilgileri (ad, fiyat, alerjen) veritabanından doldurulur.
    /// </summary>
    public static List<MenuAsistaniOnerisi> Dogrula(IEnumerable<MenuOnerisi>? oneriler, IReadOnlyList<Urun> menu)
    {
        var sonuc = new List<MenuAsistaniOnerisi>();
        if (oneriler == null)
            return sonuc;

        foreach (var oneri in oneriler)
        {
            if (oneri == null)
                continue;

            Urun? urun = menu.FirstOrDefault(u => u.Id == oneri.UrunId);
            if (urun == null || sonuc.Any(s => s.UrunId == urun.Id))
                continue;

            sonuc.Add(new MenuAsistaniOnerisi
            {
                UrunId = urun.Id,
                Ad = urun.Ad,
                Kategori = urun.Kategori?.Ad ?? string.Empty,
                Fiyat = urun.Fiyat,
                Alerjenler = urun.Alerjenler,
                Gerekce = (oneri.Gerekce ?? string.Empty).Trim()
            });

            if (sonuc.Count == MenuOnerisiCozumleyici.EnFazlaOneri)
                break;
        }

        return sonuc;
    }

    /// <summary>İstekte "sütsüz", "glutensiz" gibi kelimeler varsa karşılık gelen alerjenleri döndürür.</summary>
    public static Alerjen IstektenAlerjenler(string? istek)
    {
        string s = (istek ?? string.Empty).ToLower(Turkce);
        Alerjen sonuc = Alerjen.Yok;
        if (s.Contains("sütsüz"))
            sonuc |= Alerjen.Sut;
        if (s.Contains("glutensiz"))
            sonuc |= Alerjen.Gluten;
        if (s.Contains("kuruyemişsiz") || s.Contains("fındıksız") || s.Contains("cevizsiz"))
            sonuc |= Alerjen.Kuruyemis;
        if (s.Contains("yumurtasız"))
            sonuc |= Alerjen.Yumurta;
        return sonuc;
    }

    /// <summary>Alerjen bayraklarını ekranda gösterilecek yazıya çevirir, örn. "Süt, Gluten".</summary>
    public static string AlerjenYazisi(Alerjen alerjenler)
    {
        var adlar = new List<string>();
        if (alerjenler.HasFlag(Alerjen.Sut))
            adlar.Add("Süt");
        if (alerjenler.HasFlag(Alerjen.Gluten))
            adlar.Add("Gluten");
        if (alerjenler.HasFlag(Alerjen.Kuruyemis))
            adlar.Add("Kuruyemiş");
        if (alerjenler.HasFlag(Alerjen.Yumurta))
            adlar.Add("Yumurta");
        return adlar.Count == 0 ? "yok" : string.Join(", ", adlar);
    }

    private static MenuUrunu MenuUrununeCevir(Urun urun) => new MenuUrunu
    {
        Id = urun.Id,
        Ad = urun.Ad,
        Kategori = urun.Kategori?.Ad ?? string.Empty,
        Aciklama = urun.Aciklama,
        Alerjenler = AlerjenYazisi(urun.Alerjenler)
    };
}
