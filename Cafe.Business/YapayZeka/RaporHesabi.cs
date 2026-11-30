namespace Cafe.Business.YapayZeka;

/// <summary>
/// RaporServisi ile hesaplanan sonucun üç hâli: yapay zekaya giden düz metin,
/// yapay zeka kullanılamazsa gösterilen şablon cümle ve ekrandaki satırlar.
/// </summary>
public class RaporHesabi
{
    public DateTime Baslangic { get; set; }

    public DateTime Bitis { get; set; }

    /// <summary>Yapay zekaya gönderilen, yalnızca hesaplanmış sayıları içeren metin.</summary>
    public string Metin { get; set; } = string.Empty;

    /// <summary>Kodun kendisinin yazdığı cevap cümlesi.</summary>
    public string Sablon { get; set; } = string.Empty;

    public List<RaporAsistaniSatiri> Satirlar { get; set; } = new List<RaporAsistaniSatiri>();
}
