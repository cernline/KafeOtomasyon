using Cafe.Models.Interfaces;
using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>Kafedeki bir masa. Durumu yalnızca SiparisServisi tarafından güncellenir.</summary>
public class Masa : IPasiflestirilebilir
{
    private int _no;
    private int _kapasite;

    public int Id { get; set; }

    /// <summary>Masa numarası (benzersiz olacak); sıfırdan büyük olmalı.</summary>
    public int No
    {
        get => _no;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Masa numarası sıfırdan büyük olmalı.");
            _no = value;
        }
    }

    /// <summary>Masanın oturma kapasitesi; sıfırdan büyük olmalı.</summary>
    public int Kapasite
    {
        get => _kapasite;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Masa kapasitesi sıfırdan büyük olmalı.");
            _kapasite = value;
        }
    }

    public MasaDurumu Durum { get; set; } = MasaDurumu.Bos;

    public bool Aktif { get; set; } = true;
}
