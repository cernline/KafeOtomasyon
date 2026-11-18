using Cafe.Models.Interfaces;

namespace Cafe.Models.Entities;

/// <summary>Ürünlerin gruplandığı kategori (örn. Sıcak İçecekler, Tatlılar).</summary>
public class Kategori : IPasiflestirilebilir
{
    private string _ad = string.Empty;

    public int Id { get; set; }

    /// <summary>Kategori adı; boş olamaz.</summary>
    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kategori adı boş olamaz.", nameof(value));
            _ad = value.Trim();
        }
    }

    /// <summary>Pasif kategori yeni ekranlarda görünmez, geçmiş kayıtlarda kalır.</summary>
    public bool Aktif { get; set; } = true;
}
