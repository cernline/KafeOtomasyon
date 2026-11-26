namespace Cafe.Business.Raporlar;

/// <summary>Bir saat diliminde açılan sipariş sayısı.</summary>
public class SaatlikYogunluk
{
    /// <summary>0-23 arası saat (siparişin Acilis saati).</summary>
    public int Saat { get; set; }

    public int SiparisSayisi { get; set; }
}