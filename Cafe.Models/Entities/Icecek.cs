using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>Sıcak ya da soğuk içecek (kahve, çay, limonata vb.).</summary>
public class Icecek : Urun
{
    public IcecekBoyu Boy { get; set; } = IcecekBoyu.Orta;

    public bool SicakMi { get; set; } = true;

    public override UrunTipi Tip => UrunTipi.Icecek;

    public override string DetayMetni() =>
        $"{Ad} ({Boy}, {(SicakMi ? "Sıcak" : "Soğuk")})";

    /// <summary>
    /// İçecekler aynı makinede art arda hazırlanır: ilk içecek tam süre,
    /// her ek içecek için 1 dakika eklenir.
    /// </summary>
    public override int TahminiHazirlikDk(int adet)
    {
        AdetKontrol(adet);
        return HazirlamaSuresi + (adet - 1);
    }
}
