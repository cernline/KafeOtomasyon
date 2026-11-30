namespace Cafe.Business.YapayZeka;

/// <summary>Rapor asistanının cevabının altında gösterilen bir satır, örn. "1. Latte" | "12 adet, 840,00 ₺".</summary>
public class RaporAsistaniSatiri
{
    public string Baslik { get; set; } = string.Empty;

    public string Deger { get; set; } = string.Empty;
}
