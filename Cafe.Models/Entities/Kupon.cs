using Cafe.Models.Interfaces;

namespace Cafe.Models.Entities;

/// <summary>İndirim kuponu. Oran 0 ile 1 arasındadır (örn. 0.10 = %10); %100 kupon olmaz.</summary>
public class Kupon : IPasiflestirilebilir
{
    private string _kod = string.Empty;
    private decimal _oran;

    public int Id { get; set; }

    /// <summary>Kupon kodu (benzersiz olacak). Büyük harfe çevrilip saklanır.</summary>
    public string Kod
    {
        get => _kod;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kupon kodu boş olamaz.", nameof(value));
            _kod = KoduDuzenle(value);
        }
    }

    /// <summary>
    /// Kodu saklanan biçime getirir: boşluklar atılır, büyük harfe çevrilir, Türkçe "İ" ve "ı"
    /// düz "I" yapılır. Kupon kaydedilirken de aranırken de aynı metot kullanılır.
    /// </summary>
    public static string KoduDuzenle(string? kod)
    {
        return (kod ?? string.Empty).Trim().ToUpperInvariant().Replace('İ', 'I').Replace('ı', 'I');
    }

    /// <summary>
    /// İndirim oranı; 0'dan büyük, 1'den küçük olmalı. %100 kuponda ödenecek tutar
    /// kalmadığı için sipariş kapatılamaz, bu yüzden kabul edilmez.
    /// </summary>
    public decimal Oran
    {
        get => _oran;
        set
        {
            if (value <= 0 || value >= 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Kupon oranı %1 ile %99 arasında olmalı.");
            _oran = value;
        }
    }

    public DateTime BitisTarihi { get; set; }

    public bool Aktif { get; set; } = true;

    /// <summary>Kupon aktifse ve bitiş tarihi geçmediyse geçerlidir.</summary>
    public bool GecerliMi(DateTime simdi) => Aktif && simdi.Date <= BitisTarihi.Date;
}
