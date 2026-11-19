using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Business;

/// <summary>
/// Stokla ilgili bütün işlemler. Stoğu değiştiren her işlem bir StokHareketi
/// olarak da yazılır; böylece Malzeme.StokMiktari hareketlerin toplamına eşit kalır.
/// </summary>
public class StokServisi
{
    private readonly CafeDbContext _context;

    public StokServisi(CafeDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Satılan ürünün reçetesindeki malzemeleri stoktan düşer. Kaydetmez;
    /// sipariş kaydıyla aynı transaction içinde SiparisServisi kaydeder.
    /// Reçetesi olmayan üründe (hazır su gibi) hiçbir şey yapmaz.
    /// </summary>
    public void SatisIcinDus(int urunId, int adet, Siparis siparis)
    {
        List<UrunMalzeme> recete = ReceteGetir(urunId);

        // Önce bütün malzemeler kontrol edilir ki yarım düşüm olmasın.
        foreach (UrunMalzeme satir in recete)
        {
            decimal gereken = satir.Miktar * adet;
            if (gereken > satir.Malzeme!.StokMiktari)
                throw new YetersizStokException(satir.Malzeme.Ad, gereken, satir.Malzeme.StokMiktari);
        }

        foreach (UrunMalzeme satir in recete)
        {
            decimal gereken = satir.Miktar * adet;
            satir.Malzeme!.StokDus(gereken);
            HareketEkle(satir.Malzeme, -gereken, StokHareketTipi.Satis, siparis, null);
        }
    }

    /// <summary>
    /// Kalem çıkarılınca ya da sipariş iptal edilince düşülen stoğu geri ekler.
    /// Kaydetmez; SiparisServisi kaydeder.
    /// </summary>
    public void SatisiGeriAl(int urunId, int adet, Siparis siparis)
    {
        foreach (UrunMalzeme satir in ReceteGetir(urunId))
        {
            decimal miktar = satir.Miktar * adet;
            satir.Malzeme!.StokEkle(miktar);
            HareketEkle(satir.Malzeme, miktar, StokHareketTipi.Iptal, siparis, null);
        }
    }

    /// <summary>Malzeme alımı: stoğu artırır.</summary>
    public void StokGirisi(int malzemeId, decimal miktar, string? aciklama = null)
    {
        Malzeme malzeme = MalzemeGetir(malzemeId);
        malzeme.StokEkle(miktar);
        HareketEkle(malzeme, miktar, StokHareketTipi.Giris, null, aciklama);
        _context.SaveChanges();
    }

    /// <summary>Fire (dökülme, bozulma vb.): stoğu azaltır. Neden yazılması zorunludur.</summary>
    public void FireKaydet(int malzemeId, decimal miktar, string neden)
    {
        if (string.IsNullOrWhiteSpace(neden))
            throw new ArgumentException("Fire nedeni boş olamaz.", nameof(neden));

        Malzeme malzeme = MalzemeGetir(malzemeId);
        malzeme.StokDus(miktar);
        HareketEkle(malzeme, -miktar, StokHareketTipi.Fire, null, neden.Trim());
        _context.SaveChanges();
    }

    /// <summary>
    /// Sayım düzeltme: rafta sayılan miktar girilir, kayıtlı stokla arasındaki
    /// fark Duzeltme hareketi olarak yazılır.
    /// </summary>
    public void SayimDuzelt(int malzemeId, decimal sayilanMiktar, string? aciklama = null)
    {
        if (sayilanMiktar < 0)
            throw new ArgumentOutOfRangeException(nameof(sayilanMiktar), "Sayılan miktar negatif olamaz.");

        Malzeme malzeme = MalzemeGetir(malzemeId);
        decimal fark = sayilanMiktar - malzeme.StokMiktari;

        if (fark == 0)
            return;

        if (fark > 0)
            malzeme.StokEkle(fark);
        else
            malzeme.StokDus(-fark);

        HareketEkle(malzeme, fark, StokHareketTipi.Duzeltme, null, aciklama ?? "Sayım düzeltme");
        _context.SaveChanges();
    }

    /// <summary>Stoğu kritik seviyede ya da altında olan aktif malzemeler.</summary>
    public List<Malzeme> KritikStoklar()
    {
        // decimal karşılaştırması SQLite'ta sorun çıkardığı için bellekte yapılıyor.
        return _context.Malzemeler
            .Where(m => m.Aktif)
            .ToList()
            .Where(m => m.KritikMi)
            .OrderBy(m => m.Ad)
            .ToList();
    }

    /// <summary>Bir malzemenin hareketleri, en yeni en üstte.</summary>
    public List<StokHareketi> Hareketler(int malzemeId)
    {
        return _context.StokHareketleri
            .Where(h => h.MalzemeId == malzemeId)
            .OrderByDescending(h => h.Tarih)
            .ThenByDescending(h => h.Id)
            .ToList();
    }

    private List<UrunMalzeme> ReceteGetir(int urunId)
    {
        return _context.UrunMalzemeleri
            .Include(r => r.Malzeme)
            .Where(r => r.UrunId == urunId)
            .ToList();
    }

    private Malzeme MalzemeGetir(int malzemeId)
    {
        Malzeme? malzeme = _context.Malzemeler.Find(malzemeId);
        if (malzeme == null)
            throw new ArgumentException("Malzeme bulunamadı.", nameof(malzemeId));
        return malzeme;
    }

    private void HareketEkle(Malzeme malzeme, decimal miktar, StokHareketTipi tip, Siparis? siparis, string? aciklama)
    {
        _context.StokHareketleri.Add(new StokHareketi
        {
            Malzeme = malzeme,
            Miktar = miktar,
            Tip = tip,
            Siparis = siparis,
            Aciklama = aciklama
        });
    }
}
