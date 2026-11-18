using Cafe.Models.Interfaces;

namespace Cafe.Models.Entities;

/// <summary>Siparişi alan kafe çalışanı.</summary>
public class Personel : IPasiflestirilebilir
{
    private string _ad = string.Empty;
    private string _rol = string.Empty;

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Personel adı boş olamaz.", nameof(value));
            _ad = value.Trim();
        }
    }

    /// <summary>Çalışanın görevi (örn. Garson, Kasiyer).</summary>
    public string Rol
    {
        get => _rol;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Personel rolü boş olamaz.", nameof(value));
            _rol = value.Trim();
        }
    }

    public bool Aktif { get; set; } = true;
}
