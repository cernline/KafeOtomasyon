namespace Cafe.Models.Exceptions;

/// <summary>
/// Yapay zeka servisinden gelen cevap çözümlenemediğinde ya da kurallara uymadığında fırlatılır
/// (bozuk JSON, listede olmayan rapor türü, sınır dışı gün sayısı gibi).
/// </summary>
public class AiYanitiGecersizException : Exception
{
    public AiYanitiGecersizException(string mesaj) : base(mesaj)
    {
    }

    public AiYanitiGecersizException(string mesaj, Exception icHata) : base(mesaj, icHata)
    {
    }
}
