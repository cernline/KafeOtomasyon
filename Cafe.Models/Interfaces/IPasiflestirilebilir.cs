namespace Cafe.Models.Interfaces;

/// <summary>
/// Silinmek yerine pasif yapılabilen kayıtların ortak özellikleri.
/// Başka tabloda kullanılan kayıt silinmez, Aktif = false yapılır.
/// </summary>
public interface IPasiflestirilebilir
{
    int Id { get; set; }

    bool Aktif { get; set; }
}
