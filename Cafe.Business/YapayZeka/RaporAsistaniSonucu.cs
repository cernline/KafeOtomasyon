namespace Cafe.Business.YapayZeka;

/// <summary>Rapor asistanının ekrana verdiği sonuç: cevap cümlesi, ayrıntı satırları ve kaynak bilgisi.</summary>
public class RaporAsistaniSonucu
{
    /// <summary>Soru geçerli bir rapor türüne çevrilebildiyse true.</summary>
    public bool Anlasildi { get; set; }

    /// <summary>Doğrulanmış niyet; soru anlaşılamadıysa null.</summary>
    public RaporNiyeti? Niyet { get; set; }

    /// <summary>Ekranda gösterilen cevap cümlesi.</summary>
    public string Cevap { get; set; } = string.Empty;

    public List<RaporAsistaniSatiri> Satirlar { get; set; } = new List<RaporAsistaniSatiri>();

    /// <summary>Soruyu hangi servis anladı (Gemini ya da yedek mod).</summary>
    public AiKaynagi NiyetKaynagi { get; set; }

    /// <summary>Cevap cümlesi yapay zekadan değil koddaki şablondan geldiyse true.</summary>
    public bool SablonKullanildi { get; set; }

    /// <summary>Gemini denenip yedeğe ya da şablona geçildiyse kısa neden; yoksa null.</summary>
    public string? YedekNedeni { get; set; }

    public bool YedekMod => NiyetKaynagi == AiKaynagi.Yedek;
}
