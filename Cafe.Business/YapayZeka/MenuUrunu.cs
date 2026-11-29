namespace Cafe.Business.YapayZeka;

/// <summary>
/// Menü asistanına gönderilen ürün bilgisi. Yalnızca öneri için gerekli alanlar vardır;
/// fiyat, stok ve kişisel veri gönderilmez.
/// </summary>
public class MenuUrunu
{
    public int Id { get; set; }

    public string Ad { get; set; } = string.Empty;

    public string Kategori { get; set; } = string.Empty;

    /// <summary>Yedek modda kelime aramak için kullanılır, Gemini'ye gönderilmez.</summary>
    public string? Aciklama { get; set; }

    /// <summary>Veritabanındaki alerjenlerin yazısı (örn. "Süt, Gluten"); yoksa "yok".</summary>
    public string Alerjenler { get; set; } = "yok";
}
