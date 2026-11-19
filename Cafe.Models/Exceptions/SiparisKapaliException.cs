namespace Cafe.Models.Exceptions;

/// <summary>
/// Artık değiştirilemeyen bir siparişte (kapanmış, iptal edilmiş ya da
/// ödeme alınmış) değişiklik yapılmak istendiğinde fırlatılır.
/// </summary>
public class SiparisKapaliException : Exception
{
    public SiparisKapaliException(string mesaj) : base(mesaj)
    {
    }
}
