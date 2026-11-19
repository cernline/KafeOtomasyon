using Cafe.Models.Entities;

namespace Cafe.Business.Indirimler;

/// <summary>
/// Bir indirim kuralı. Yeni bir indirim türü eklemek için bu arayüzü
/// uygulayan bir sınıf yazıp IndirimServisi'ndeki listeye eklemek yeterlidir.
/// </summary>
public interface IIndirimKurali
{
    string Ad { get; }

    /// <summary>
    /// Verilen tutar üzerinden indirim miktarını hesaplar.
    /// Kural bu siparişe uymuyorsa 0 döner.
    /// </summary>
    decimal IndirimHesapla(Siparis siparis, decimal tutar);
}
