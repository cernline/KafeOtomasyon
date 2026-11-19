using Cafe.Models.Enums;
using Cafe.Models.Exceptions;

namespace Cafe.Business.Odemeler;

/// <summary>Kartla ödeme: karttan kalan tutardan fazlası çekilemez, para üstü olmaz.</summary>
public class KartOdeme : IOdemeYontemi
{
    public OdemeYontemi Yontem => OdemeYontemi.Kart;

    public OdemeSonucu Hesapla(decimal kalanTutar, decimal verilenTutar)
    {
        if (verilenTutar <= 0)
            throw new GecersizOdemeException("Ödeme tutarı sıfırdan büyük olmalı.");

        if (verilenTutar > kalanTutar)
            throw new GecersizOdemeException(
                $"Kartla kalan tutardan fazla ödeme alınamaz. Kalan: {kalanTutar:0.00} TL.");

        return new OdemeSonucu(verilenTutar, 0);
    }
}
