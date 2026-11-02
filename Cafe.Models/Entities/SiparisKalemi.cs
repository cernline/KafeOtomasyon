namespace Cafe.Models.Entities;

/// <summary>Siparişteki bir ürün satırı.</summary>
public class SiparisKalemi
{
    private int _adet;
    private decimal _birimFiyat;

    public int Id { get; set; }

    public int SiparisId { get; set; }
    public Siparis? Siparis { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public int Adet
    {
        get => _adet;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Adet sıfırdan büyük olmalı.");
            _adet = value;
        }
    }

    /// <summary>Satış anındaki birim fiyat. Ürün fiyatı sonra değişse bile bu satır değişmez.</summary>
    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Birim fiyat sıfırdan büyük olmalı.");
            _birimFiyat = value;
        }
    }

    /// <summary>Satırın toplam tutarı.</summary>
    public decimal Tutar => BirimFiyat * Adet;
}
