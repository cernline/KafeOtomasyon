using Cafe.Models.Enums;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// Ekranda gösterilen, doğrulanmış öneri. Ad, fiyat ve alerjenler yapay zekanın
/// cümlesinden değil veritabanındaki üründen doldurulur; yapay zekadan yalnızca gerekçe gelir.
/// </summary>
public class MenuAsistaniOnerisi
{
    public int UrunId { get; set; }

    public string Ad { get; set; } = string.Empty;

    public string Kategori { get; set; } = string.Empty;

    public decimal Fiyat { get; set; }

    /// <summary>Veritabanındaki Urun.Alerjenler alanı.</summary>
    public Alerjen Alerjenler { get; set; }

    public string Gerekce { get; set; } = string.Empty;
}
