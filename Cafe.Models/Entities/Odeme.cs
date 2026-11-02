using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>Bir siparişe yapılan ödeme. Bir siparişe birden fazla ödeme eklenebilir.</summary>
public class Odeme
{
    private decimal _tutar;

    public int Id { get; set; }

    public int SiparisId { get; set; }
    public Siparis? Siparis { get; set; }

    public OdemeYontemi Yontem { get; set; }

    /// <summary>Siparişe sayılan net tutar. Nakitte verilen para ve para üstü burada tutulmaz.</summary>
    public decimal Tutar
    {
        get => _tutar;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Ödeme tutarı sıfırdan büyük olmalı.");
            _tutar = value;
        }
    }

    public DateTime Tarih { get; set; } = DateTime.Now;
}
