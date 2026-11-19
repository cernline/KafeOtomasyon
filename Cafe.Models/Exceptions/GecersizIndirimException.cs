namespace Cafe.Models.Exceptions;

/// <summary>Kupon bulunamadığında, pasif olduğunda ya da süresi dolduğunda fırlatılır.</summary>
public class GecersizIndirimException : Exception
{
    public GecersizIndirimException(string mesaj) : base(mesaj)
    {
    }
}
