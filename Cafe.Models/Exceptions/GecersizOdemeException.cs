namespace Cafe.Models.Exceptions;

/// <summary>Ödeme tutarı kabul edilemediğinde fırlatılır (örn. kartla fazla ödeme).</summary>
public class GecersizOdemeException : Exception
{
    public GecersizOdemeException(string mesaj) : base(mesaj)
    {
    }
}
