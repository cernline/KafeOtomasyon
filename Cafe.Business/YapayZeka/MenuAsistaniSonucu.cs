namespace Cafe.Business.YapayZeka;

/// <summary>Menü asistanının ekrana verdiği sonuç: öneriler ve cevabın kaynağı.</summary>
public class MenuAsistaniSonucu
{
    public MenuAsistaniSonucu(List<MenuAsistaniOnerisi> oneriler, AiKaynagi? kaynak, string? yedekNedeni = null)
    {
        Oneriler = oneriler;
        Kaynak = kaynak;
        YedekNedeni = yedekNedeni;
    }

    public List<MenuAsistaniOnerisi> Oneriler { get; }

    /// <summary>Cevabı veren servis. Filtreden sonra menüde ürün kalmadıysa hiçbir servise sorulmaz, null olur.</summary>
    public AiKaynagi? Kaynak { get; }

    /// <summary>Gemini denenip yedeğe geçildiyse kısa neden; yoksa null.</summary>
    public string? YedekNedeni { get; }

    public bool YedekMod => Kaynak == AiKaynagi.Yedek;
}
