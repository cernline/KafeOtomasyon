namespace Cafe.Models.Exceptions;

/// <summary>
/// Bir kayıt ne silinebiliyor ne de pasifleştirilebiliyorsa fırlatılır
/// (örn. aktif ürünü olan kategori, boş olmayan masa).
/// </summary>
public class SilmeEngellendiException : Exception
{
    public SilmeEngellendiException(string mesaj) : base(mesaj)
    {
    }
}
