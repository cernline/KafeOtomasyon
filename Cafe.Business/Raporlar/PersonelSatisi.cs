namespace Cafe.Business.Raporlar;

/// <summary>Bir personelin kapattığı siparişlerin özeti.</summary>
public class PersonelSatisi
{
    public int PersonelId { get; set; }

    public string PersonelAdi { get; set; } = string.Empty;

    public int SiparisSayisi { get; set; }

    /// <summary>Kapanan siparişlerin Toplam tutarlarının toplamı.</summary>
    public decimal Ciro { get; set; }
}