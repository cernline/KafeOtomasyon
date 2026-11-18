using Cafe.Models.Interfaces;
using Cafe.Models.Exceptions;

namespace Cafe.Models.Entities;

/// <summary>Reçetelerde kullanılan ve stoğu takip edilen hammadde (süt, kahve çekirdeği vb.).</summary>
public class Malzeme : IPasiflestirilebilir
{
    private string _ad = string.Empty;

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Malzeme adı boş olamaz.", nameof(value));
            _ad = value.Trim();
        }
    }

    /// <summary>Ölçü birimi (örn. ml, g, adet).</summary>
    public string Birim { get; set; } = string.Empty;

    /// <summary>Mevcut stok. Yalnızca StokEkle ve StokDus ile değişir.</summary>
    public decimal StokMiktari { get; private set; }

    /// <summary>Bu seviyenin altına inince kritik stok uyarısı verilir.</summary>
    public decimal KritikSeviye { get; set; }

    public bool Aktif { get; set; } = true;

    /// <summary>Stok kritik seviyede ya da altında mı?</summary>
    public bool KritikMi => StokMiktari <= KritikSeviye;

    public void StokEkle(decimal miktar)
    {
        if (miktar <= 0)
            throw new ArgumentOutOfRangeException(nameof(miktar), "Eklenecek miktar sıfırdan büyük olmalı.");
        StokMiktari += miktar;
    }

    public void StokDus(decimal miktar)
    {
        if (miktar <= 0)
            throw new ArgumentOutOfRangeException(nameof(miktar), "Düşülecek miktar sıfırdan büyük olmalı.");
        if (miktar > StokMiktari)
            throw new YetersizStokException(Ad, miktar, StokMiktari);
        StokMiktari -= miktar;
    }
}
