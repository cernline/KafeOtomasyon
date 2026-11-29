namespace Cafe.Business.YapayZeka;

/// <summary>
/// Yapay zeka servisinin döndürdüğü sonuç. Değerin yanında cevabın kaynağını
/// (Gemini ya da yedek mod) taşır; yedeğe geçildiyse nedenini de yazar.
/// </summary>
public class AiSonucu<T>
{
    public AiSonucu(T deger, AiKaynagi kaynak, string? yedekNedeni = null)
    {
        Deger = deger;
        Kaynak = kaynak;
        YedekNedeni = yedekNedeni;
    }

    public T Deger { get; }

    public AiKaynagi Kaynak { get; }

    /// <summary>Gemini denenip yedeğe geçildiyse kısa neden (örn. "zaman aşımı"); yoksa null.</summary>
    public string? YedekNedeni { get; }

    /// <summary>Ekranda gösterilecek kısa etiket.</summary>
    public string Etiket => Kaynak == AiKaynagi.Gemini ? "Yapay zeka (Gemini)" : "Yedek mod";
}
