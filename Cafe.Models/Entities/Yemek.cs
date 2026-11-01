using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>Sıcak ya da soğuk yemek (tost, sandviç, makarna vb.).</summary>
public class Yemek : Urun
{
    public override UrunTipi Tip => UrunTipi.Yemek;

    public override string DetayMetni() => $"{Ad} (Yemek)";

    // TahminiHazirlikDk: yemekler tek tek pişirildiği için
    // taban sınıftaki varsayılan hesap (süre x adet) kullanılır.
}
