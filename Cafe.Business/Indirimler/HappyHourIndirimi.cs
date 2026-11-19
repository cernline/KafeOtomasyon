using Cafe.Models.Entities;

namespace Cafe.Business.Indirimler;

/// <summary>Sipariş happy hour saatlerinde açıldıysa bütün ürünlere indirim uygular.</summary>
public class HappyHourIndirimi : IIndirimKurali
{
    private readonly KafeAyarlari _ayarlar;

    public HappyHourIndirimi(KafeAyarlari ayarlar)
    {
        _ayarlar = ayarlar;
    }

    public string Ad => "Happy Hour";

    public decimal IndirimHesapla(Siparis siparis, decimal tutar)
    {
        // Siparişin açıldığı saate bakılır, ödeme saatine değil.
        TimeSpan saat = siparis.Acilis.TimeOfDay;
        bool happyHourda = saat >= _ayarlar.HappyHourBaslangic && saat < _ayarlar.HappyHourBitis;

        if (!happyHourda)
            return 0;

        return tutar * _ayarlar.HappyHourOrani;
    }
}
