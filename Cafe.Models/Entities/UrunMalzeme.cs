namespace Cafe.Models.Entities;

/// <summary>Reçete satırı: bir ürünün üretiminde kullanılan malzeme ve miktarı.</summary>
public class UrunMalzeme
{
    private decimal _miktar;

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public int MalzemeId { get; set; }
    public Malzeme? Malzeme { get; set; }

    /// <summary>Bir adet ürün için gereken malzeme miktarı; sıfırdan büyük olmalı.</summary>
    public decimal Miktar
    {
        get => _miktar;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Reçete miktarı sıfırdan büyük olmalı.");
            _miktar = value;
        }
    }
}
