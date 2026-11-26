namespace Cafe.Business.Raporlar;

/// <summary>En çok satan ürünler raporunun bir satırı.</summary>
public class UrunSatisi
{
    public int UrunId { get; set; }

    public string UrunAdi { get; set; } = string.Empty;

    /// <summary>Satılan toplam adet.</summary>
    public int Adet { get; set; }

    /// <summary>Kalemlerin indirimsiz tutar toplamı (birim fiyat x adet).</summary>
    public decimal Tutar { get; set; }
}