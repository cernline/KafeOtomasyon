using Cafe.Models.Interfaces;

namespace Cafe.Models.Entities;

/// <summary>Kayıtlı müşteri. Siparişlerde isteğe bağlı olarak kullanılır.</summary>
public class Musteri : IPasiflestirilebilir
{
    private string _ad = string.Empty;
    private string? _telefon;

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Müşteri adı boş olamaz.", nameof(value));
            _ad = value.Trim();
        }
    }

    /// <summary>Telefon numarası (isteğe bağlı). Girilirse 10-15 haneli olmalı.</summary>
    public string? Telefon
    {
        get => _telefon;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _telefon = null;
                return;
            }

            int haneSayisi = value.Count(char.IsDigit);
            if (haneSayisi < 10 || haneSayisi > 15)
                throw new ArgumentException("Telefon numarası 10 ile 15 hane arasında olmalı.", nameof(value));

            _telefon = value.Trim();
        }
    }

    public bool Aktif { get; set; } = true;
}
