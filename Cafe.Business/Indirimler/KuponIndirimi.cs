using Cafe.Models.Entities;

namespace Cafe.Business.Indirimler;

/// <summary>Siparişe kupon uygulandıysa kuponun oranı kadar indirim yapar.</summary>
public class KuponIndirimi : IIndirimKurali
{
    public string Ad => "Kupon";

    public decimal IndirimHesapla(Siparis siparis, decimal tutar)
    {
        if (siparis.Kupon == null)
            return 0;

        return tutar * siparis.Kupon.Oran;
    }
}
