namespace Cafe.Business.Odemeler;

/// <summary>Bir ödeme hesabının sonucu.</summary>
public class OdemeSonucu
{
    /// <summary>Siparişe sayılan net tutar (veritabanına bu yazılır).</summary>
    public decimal SayilanTutar { get; }

    /// <summary>Müşteriye geri verilecek para. Yalnızca ekranda gösterilir, kaydedilmez.</summary>
    public decimal ParaUstu { get; }

    public OdemeSonucu(decimal sayilanTutar, decimal paraUstu)
    {
        SayilanTutar = sayilanTutar;
        ParaUstu = paraUstu;
    }
}
