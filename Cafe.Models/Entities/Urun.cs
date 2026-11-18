using Cafe.Models.Interfaces;
using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>
/// Satılan ürünlerin soyut temel sınıfı. Doğrudan oluşturulamaz;
/// Icecek, Yemek ve Tatli alt sınıfları kullanılır.
/// </summary>
public abstract class Urun : IPasiflestirilebilir
{
    private string _ad = string.Empty;
    private decimal _fiyat;
    private int _hazirlamaSuresi;

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ürün adı boş olamaz.", nameof(value));
            _ad = value.Trim();
        }
    }

    /// <summary>KDV dahil satış fiyatı; sıfırdan büyük olmalı.</summary>
    public decimal Fiyat
    {
        get => _fiyat;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Fiyat sıfırdan büyük olmalı.");
            _fiyat = value;
        }
    }

    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

    /// <summary>Bir adet ürünün tahmini hazırlanma süresi (dakika).</summary>
    public int HazirlamaSuresi
    {
        get => _hazirlamaSuresi;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Hazırlama süresi negatif olamaz.");
            _hazirlamaSuresi = value;
        }
    }

    public bool Aktif { get; set; } = true;

    /// <summary>Üründe bulunan alerjenler (birden fazla olabilir).</summary>
    public Alerjen Alerjenler { get; set; } = Alerjen.Yok;

    public string? Aciklama { get; set; }

    /// <summary>Ürünün reçetesi (hangi malzemeden ne kadar kullanıldığı).</summary>
    public List<UrunMalzeme> Receteler { get; set; } = new();

    /// <summary>Ürünün hangi alt sınıfa ait olduğu.</summary>
    public abstract UrunTipi Tip { get; }

    /// <summary>Ekranda gösterilecek, ürün türüne özel kısa açıklama.</summary>
    public abstract string DetayMetni();

    /// <summary>
    /// Verilen adet için tahmini hazırlık süresi (dakika).
    /// Varsayılan: her adet sırayla hazırlanır. Alt sınıflar kendine göre değiştirebilir.
    /// </summary>
    public virtual int TahminiHazirlikDk(int adet)
    {
        AdetKontrol(adet);
        return HazirlamaSuresi * adet;
    }

    protected static void AdetKontrol(int adet)
    {
        if (adet <= 0)
            throw new ArgumentOutOfRangeException(nameof(adet), "Adet sıfırdan büyük olmalı.");
    }
}
