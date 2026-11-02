using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>
/// Bir malzemenin stoğunu değiştiren kayıt. Miktar işaretlidir:
/// Giris ve Iptal pozitif, Satis ve Fire negatif, Duzeltme her iki yönde olabilir.
/// Malzeme.StokMiktari, bu hareketlerin toplamına eşit olmalıdır.
/// </summary>
public class StokHareketi
{
    private decimal _miktar;

    public int Id { get; set; }

    public int MalzemeId { get; set; }
    public Malzeme? Malzeme { get; set; }

    /// <summary>İşaretli miktar; sıfır olamaz.</summary>
    public decimal Miktar
    {
        get => _miktar;
        set
        {
            if (value == 0)
                throw new ArgumentException("Stok hareketi miktarı sıfır olamaz.", nameof(value));
            _miktar = value;
        }
    }

    public StokHareketTipi Tip { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    /// <summary>Satış ya da iptal hareketlerinde ilgili sipariş.</summary>
    public int? SiparisId { get; set; }
    public Siparis? Siparis { get; set; }

    public string? Aciklama { get; set; }
}
