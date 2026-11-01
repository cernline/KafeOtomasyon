namespace Cafe.Models.Enums;

/// <summary>
/// Bir üründe bulunabilen alerjenler. Bit bayrağı olarak tanımlıdır,
/// böylece bir ürün birden fazla alerjen içerebilir (örn. Sut | Gluten).
/// </summary>
[Flags]
public enum Alerjen
{
    Yok = 0,
    Sut = 1,
    Gluten = 2,
    Kuruyemis = 4,
    Yumurta = 8
}
