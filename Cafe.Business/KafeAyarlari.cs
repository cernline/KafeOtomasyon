namespace Cafe.Business;

/// <summary>
/// İş kurallarında kullanılan ayarlar. Değerler koda sabit yazılmaz,
/// uygulama açılırken appsettings.json dosyasından okunup buraya doldurulur.
/// </summary>
public class KafeAyarlari
{
    private decimal _kdvOrani = 0.10m;
    private decimal _happyHourOrani = 0.20m;

    /// <summary>KDV oranı (örn. 0.10 = %10). Fiyatlar KDV dahildir.</summary>
    public decimal KdvOrani
    {
        get => _kdvOrani;
        set
        {
            if (value < 0 || value >= 1)
                throw new ArgumentOutOfRangeException(nameof(value), "KDV oranı 0 ile 1 arasında olmalı.");
            _kdvOrani = value;
        }
    }

    /// <summary>Happy hour başlangıç saati (dahil).</summary>
    public TimeSpan HappyHourBaslangic { get; set; } = new TimeSpan(15, 0, 0);

    /// <summary>Happy hour bitiş saati (dahil değil).</summary>
    public TimeSpan HappyHourBitis { get; set; } = new TimeSpan(17, 0, 0);

    /// <summary>Happy hour indirim oranı (örn. 0.20 = %20).</summary>
    public decimal HappyHourOrani
    {
        get => _happyHourOrani;
        set
        {
            if (value < 0 || value >= 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Happy hour oranı 0 ile 1 arasında olmalı.");
            _happyHourOrani = value;
        }
    }
}
