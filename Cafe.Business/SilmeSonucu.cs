namespace Cafe.Business;

/// <summary>Silme işleminin nasıl sonuçlandığını bildirir.</summary>
public enum SilmeSonucu
{
    /// <summary>Kayıt veritabanından gerçekten silindi.</summary>
    Silindi = 0,

    /// <summary>Kayıt başka yerde kullanıldığı için silinmedi, pasif yapıldı.</summary>
    Pasiflestirildi = 1
}
