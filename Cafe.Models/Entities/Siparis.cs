using Cafe.Models.Enums;

namespace Cafe.Models.Entities;

/// <summary>Bir masaya ait sipariş. Tutarlar SiparisServisi tarafından hesaplanır.</summary>
public class Siparis
{
    public int Id { get; set; }

    public int MasaId { get; set; }
    public Masa? Masa { get; set; }

    public int PersonelId { get; set; }
    public Personel? Personel { get; set; }

    /// <summary>İsteğe bağlı: siparişin ait olduğu kayıtlı müşteri.</summary>
    public int? MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    /// <summary>İsteğe bağlı: siparişe uygulanan kupon.</summary>
    public int? KuponId { get; set; }
    public Kupon? Kupon { get; set; }

    public DateTime Acilis { get; set; } = DateTime.Now;

    /// <summary>Sipariş kapanınca ya da iptal edilince dolar.</summary>
    public DateTime? Kapanis { get; set; }

    public SiparisDurumu Durum { get; set; } = SiparisDurumu.Acik;

    /// <summary>İndirimler uygulanmadan önceki kalem toplamı (KDV dahil).</summary>
    public decimal AraToplam { get; set; }

    /// <summary>Happy hour ve kupondan gelen toplam indirim tutarı.</summary>
    public decimal Indirim { get; set; }

    /// <summary>Toplamın içindeki KDV tutarı (bilgi amaçlı).</summary>
    public decimal Kdv { get; set; }

    /// <summary>Ödenecek tutar = AraToplam - Indirim.</summary>
    public decimal Toplam { get; set; }

    public List<SiparisKalemi> Kalemler { get; set; } = new();

    public List<Odeme> Odemeler { get; set; } = new();

    /// <summary>Şimdiye kadar siparişe sayılan toplam ödeme.</summary>
    public decimal OdenenToplam => Odemeler.Sum(o => o.Tutar);

    /// <summary>Ödenmesi kalan tutar.</summary>
    public decimal KalanTutar => Toplam - OdenenToplam;
}
