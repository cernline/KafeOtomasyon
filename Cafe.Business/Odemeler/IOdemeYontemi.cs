using Cafe.Models.Enums;

namespace Cafe.Business.Odemeler;

/// <summary>Bir ödeme yöntemi. Nakit ve kart, verilen tutarı farklı şekilde değerlendirir.</summary>
public interface IOdemeYontemi
{
    OdemeYontemi Yontem { get; }

    /// <summary>
    /// Müşterinin verdiği tutara göre siparişe ne kadar sayılacağını hesaplar.
    /// </summary>
    /// <param name="kalanTutar">Siparişte ödenmesi kalan tutar.</param>
    /// <param name="verilenTutar">Müşterinin verdiği / karttan çekilecek tutar.</param>
    OdemeSonucu Hesapla(decimal kalanTutar, decimal verilenTutar);
}
