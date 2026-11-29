namespace Cafe.Business.YapayZeka;

/// <summary>Menü asistanının önerdiği bir ürün ve kısa gerekçesi.</summary>
public class MenuOnerisi
{
    public int UrunId { get; set; }

    public string Gerekce { get; set; } = string.Empty;
}
