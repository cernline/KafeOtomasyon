using Cafe.Models.Enums;

namespace Cafe.Business.Raporlar;

/// <summary>Bir ödeme yöntemiyle alınan ödemelerin özeti.</summary>
public class OdemeDagilimi
{
    public OdemeYontemi Yontem { get; set; }

    public int OdemeSayisi { get; set; }

    public decimal Tutar { get; set; }
}