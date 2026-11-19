using Cafe.Models.Entities;

namespace Cafe.Business.Indirimler;

/// <summary>
/// Siparişin tutarlarını hesaplar. İndirim kuralları listedeki sırayla
/// uygulanır: önce happy hour, sonra kupon. Her kural bir öncekinden
/// kalan tutar üzerinden hesaplanır.
/// </summary>
public class IndirimServisi
{
    private readonly KafeAyarlari _ayarlar;
    private readonly List<IIndirimKurali> _kurallar;

    public IndirimServisi(KafeAyarlari ayarlar)
    {
        _ayarlar = ayarlar;
        _kurallar = new List<IIndirimKurali>
        {
            new HappyHourIndirimi(ayarlar),
            new KuponIndirimi()
        };
    }

    /// <summary>Siparişin AraToplam, Indirim, Toplam ve Kdv alanlarını yeniden hesaplar.</summary>
    public void TutarlariHesapla(Siparis siparis)
    {
        decimal araToplam = siparis.Kalemler.Sum(k => k.Tutar);
        decimal kalan = araToplam;

        foreach (IIndirimKurali kural in _kurallar)
        {
            kalan -= kural.IndirimHesapla(siparis, kalan);
        }

        decimal toplam = Math.Round(kalan, 2);

        siparis.AraToplam = araToplam;
        siparis.Toplam = toplam;
        siparis.Indirim = araToplam - toplam;
        // Fiyatlar KDV dahil olduğu için KDV toplamın içinden ayrılır (bilgi amaçlı).
        siparis.Kdv = Math.Round(toplam * _ayarlar.KdvOrani / (1 + _ayarlar.KdvOrani), 2);
    }

    /// <summary>Siparişe hangi indirimlerin ne kadar uygulandığını listeler (adisyonda göstermek için).</summary>
    public Dictionary<string, decimal> IndirimDokumu(Siparis siparis)
    {
        var dokum = new Dictionary<string, decimal>();
        decimal kalan = siparis.Kalemler.Sum(k => k.Tutar);

        foreach (IIndirimKurali kural in _kurallar)
        {
            decimal indirim = kural.IndirimHesapla(siparis, kalan);
            if (indirim > 0)
            {
                dokum[kural.Ad] = Math.Round(indirim, 2);
                kalan -= indirim;
            }
        }

        return dokum;
    }
}
