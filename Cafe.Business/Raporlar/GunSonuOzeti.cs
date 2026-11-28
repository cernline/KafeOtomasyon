using Cafe.Models.Entities;

namespace Cafe.Business.Raporlar;

/// <summary>
/// Gün sonu (günlük kapanış) raporunun bütün bilgileri. RaporServisi.GunSonu
/// doldurur; rapor ekranı ve XtraReport yalnızca bu nesneyi gösterir.
/// </summary>
public class GunSonuOzeti
{
    public DateTime Gun { get; set; }

    public int KapananSiparisSayisi { get; set; }

    public int IptalSayisi { get; set; }

    /// <summary>Kapanan siparişlerin toplamı. İptal ve açık siparişler girmez.</summary>
    public decimal Ciro { get; set; }

    public List<OdemeDagilimi> OdemeDagilimlari { get; set; } = new();

    public List<UrunSatisi> EnCokSatanlar { get; set; } = new();

    public List<FireOzeti> Fireler { get; set; } = new();

    public List<Malzeme> KritikStoklar { get; set; } = new();
}
