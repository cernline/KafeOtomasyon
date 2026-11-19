using Cafe.Models.Enums;
using Cafe.Models.Exceptions;

namespace Cafe.Business.Odemeler;

/// <summary>Nakit ödeme: müşteri fazla para verebilir, fark para üstü olarak geri verilir.</summary>
public class NakitOdeme : IOdemeYontemi
{
    public OdemeYontemi Yontem => OdemeYontemi.Nakit;

    public OdemeSonucu Hesapla(decimal kalanTutar, decimal verilenTutar)
    {
        if (verilenTutar <= 0)
            throw new GecersizOdemeException("Ödeme tutarı sıfırdan büyük olmalı.");

        if (verilenTutar > kalanTutar)
            return new OdemeSonucu(kalanTutar, verilenTutar - kalanTutar);

        return new OdemeSonucu(verilenTutar, 0);
    }
}
