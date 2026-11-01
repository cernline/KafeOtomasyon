using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>Tatlı (cheesecake, brownie vb.).</summary>
public class Tatli : Urun
{
    public override UrunTipi Tip => UrunTipi.Tatli;

    public override string DetayMetni() => $"{Ad} (Tatlı)";

    /// <summary>
    /// Tatlılar önceden hazır tutulduğu için süre, adetten bağımsızdır;
    /// yalnızca servis hazırlığı kadar bekleme olur.
    /// </summary>
    public override int TahminiHazirlikDk(int adet)
    {
        AdetKontrol(adet);
        return HazirlamaSuresi;
    }
}
