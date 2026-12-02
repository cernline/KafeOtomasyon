using Cafe.Business.Indirimler;
using Cafe.Business.Odemeler;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Business;

/// <summary>
/// Sipariş akışının tamamı: masa açma, kalem ekleme/çıkarma, kupon,
/// hesap isteme, ödeme, kapanış ve iptal. Masa durumunu yalnızca bu sınıf değiştirir.
/// </summary>
public class SiparisServisi
{
    private readonly CafeDbContext _context;
    private readonly StokServisi _stokServisi;
    private readonly IndirimServisi _indirimServisi;
    private readonly Func<DateTime> _simdi;

    /// <param name="simdi">Testlerde saati sabitlemek için; verilmezse sistem saati kullanılır.</param>
    public SiparisServisi(CafeDbContext context, KafeAyarlari ayarlar, Func<DateTime>? simdi = null)
    {
        _context = context;
        _stokServisi = new StokServisi(context);
        _indirimServisi = new IndirimServisi(ayarlar);
        _simdi = simdi ?? (() => DateTime.Now);
    }

    /// <summary>Boş bir masada yeni sipariş açar ve masayı Dolu yapar.</summary>
    public Siparis SiparisAc(int masaId, int personelId, int? musteriId = null)
    {
        Masa? masa = _context.Masalar.Find(masaId);
        if (masa == null || !masa.Aktif)
            throw new InvalidOperationException("Masa bulunamadı ya da kullanımda değil.");

        if (AcikSiparisGetir(masaId) != null)
            throw new InvalidOperationException($"Masa {masa.No} için zaten açık bir sipariş var.");

        var siparis = new Siparis
        {
            MasaId = masaId,
            PersonelId = personelId,
            MusteriId = musteriId,
            Acilis = _simdi(),
            Durum = SiparisDurumu.Acik
        };

        masa.Durum = MasaDurumu.Dolu;
        _context.Siparisler.Add(siparis);
        _context.SaveChanges();
        return siparis;
    }

    /// <summary>
    /// Boş masada siparişi açar ve ilk ürünü ekler. İkisi tek transaction içindedir:
    /// ürün eklenemezse (stok yetersiz gibi) sipariş de açılmaz, masa boş kalır.
    /// </summary>
    public Siparis SiparisAcVeKalemEkle(int masaId, int personelId, int? musteriId, int urunId, int adet)
    {
        using var transaction = _context.Database.BeginTransaction();

        Siparis siparis = SiparisAc(masaId, personelId, musteriId);
        KalemiHazirla(siparis.Id, urunId, adet);

        _context.SaveChanges();
        transaction.Commit();
        return siparis;
    }

    /// <summary>Masanın devam eden (Acik ya da HesapIstendi) siparişini getirir; yoksa null.</summary>
    public Siparis? AcikSiparisGetir(int masaId)
    {
        return SiparisSorgusu()
            .FirstOrDefault(s => s.MasaId == masaId
                && (s.Durum == SiparisDurumu.Acik || s.Durum == SiparisDurumu.HesapIstendi));
    }

    public Siparis SiparisGetir(int siparisId)
    {
        Siparis? siparis = SiparisSorgusu().FirstOrDefault(s => s.Id == siparisId);
        if (siparis == null)
            throw new InvalidOperationException("Sipariş bulunamadı.");
        return siparis;
    }

    /// <summary>
    /// Siparişe ürün ekler ve reçetedeki malzemeleri stoktan düşer.
    /// İkisi tek transaction içindedir: biri başarısız olursa diğeri de geri alınır.
    /// </summary>
    public SiparisKalemi KalemEkle(int siparisId, int urunId, int adet)
    {
        using var transaction = _context.Database.BeginTransaction();

        SiparisKalemi kalem = KalemiHazirla(siparisId, urunId, adet);

        _context.SaveChanges();
        transaction.Commit();
        return kalem;
    }

    /// <summary>Kalemi siparişe ekler ve stoğu düşer ama kaydetmez; çağıran metot kaydeder.</summary>
    private SiparisKalemi KalemiHazirla(int siparisId, int urunId, int adet)
    {
        Siparis siparis = SiparisGetir(siparisId);
        KalemDegisebilirMi(siparis);

        Urun? urun = _context.Urunler.Find(urunId);
        if (urun == null || !urun.Aktif)
            throw new InvalidOperationException("Ürün bulunamadı ya da satışta değil.");

        _stokServisi.SatisIcinDus(urunId, adet, siparis);

        var kalem = new SiparisKalemi
        {
            Urun = urun,
            Adet = adet,
            // Fiyat satış anında kopyalanır; ürün fiyatı sonra değişse de bu satır aynı kalır.
            BirimFiyat = urun.Fiyat
        };
        siparis.Kalemler.Add(kalem);
        _indirimServisi.TutarlariHesapla(siparis);
        return kalem;
    }

    /// <summary>Siparişten bir kalemi çıkarır ve düşülen stoğu geri ekler.</summary>
    public void KalemCikar(int siparisId, int kalemId)
    {
        Siparis siparis = SiparisGetir(siparisId);
        KalemDegisebilirMi(siparis);

        SiparisKalemi? kalem = siparis.Kalemler.FirstOrDefault(k => k.Id == kalemId);
        if (kalem == null)
            throw new InvalidOperationException("Kalem bu siparişte bulunamadı.");

        using var transaction = _context.Database.BeginTransaction();

        _stokServisi.SatisiGeriAl(kalem.UrunId, kalem.Adet, siparis);
        siparis.Kalemler.Remove(kalem);
        _context.SiparisKalemleri.Remove(kalem);
        _indirimServisi.TutarlariHesapla(siparis);

        _context.SaveChanges();
        transaction.Commit();
    }

    /// <summary>Siparişe kupon uygular. Kupon yoksa, pasifse ya da süresi dolmuşsa hata verir.</summary>
    public void KuponUygula(int siparisId, string kuponKodu)
    {
        Siparis siparis = SiparisGetir(siparisId);
        DevamEdiyorMu(siparis);
        OdemeAlinmamisOlmali(siparis);

        // Türkçe ayarda "i" büyük harfe "İ" olarak çevrilebiliyor, kodlar ise düz "I" ile kayıtlı.
        string kod = Kupon.KoduDuzenle(kuponKodu);
        Kupon? kupon = _context.Kuponlar.FirstOrDefault(k => k.Kod == kod);

        if (kupon == null)
            throw new GecersizIndirimException($"'{kod}' kodlu kupon bulunamadı.");
        if (!kupon.GecerliMi(_simdi()))
            throw new GecersizIndirimException($"'{kod}' kuponu pasif ya da süresi dolmuş.");

        siparis.Kupon = kupon;
        _indirimServisi.TutarlariHesapla(siparis);
        _context.SaveChanges();
    }

    public void KuponKaldir(int siparisId)
    {
        Siparis siparis = SiparisGetir(siparisId);
        DevamEdiyorMu(siparis);
        OdemeAlinmamisOlmali(siparis);

        siparis.Kupon = null;
        siparis.KuponId = null;
        _indirimServisi.TutarlariHesapla(siparis);
        _context.SaveChanges();
    }

    /// <summary>Hesap istenir: artık kalem eklenemez, masa HesapBekliyor olur.</summary>
    public void HesapIste(int siparisId)
    {
        Siparis siparis = SiparisGetir(siparisId);
        DevamEdiyorMu(siparis);

        if (siparis.Kalemler.Count == 0)
            throw new InvalidOperationException("Boş sipariş için hesap istenemez.");

        siparis.Durum = SiparisDurumu.HesapIstendi;
        siparis.Masa!.Durum = MasaDurumu.HesapBekliyor;
        _context.SaveChanges();
    }

    /// <summary>Hesap istendikten sonra vazgeçilirse sipariş tekrar açılır (ödeme alınmadıysa).</summary>
    public void HesabiGeriAl(int siparisId)
    {
        Siparis siparis = SiparisGetir(siparisId);

        if (siparis.Durum != SiparisDurumu.HesapIstendi)
            throw new InvalidOperationException("Sipariş hesap bekliyor durumunda değil.");
        OdemeAlinmamisOlmali(siparis);

        siparis.Durum = SiparisDurumu.Acik;
        siparis.Masa!.Durum = MasaDurumu.Dolu;
        _context.SaveChanges();
    }

    /// <summary>
    /// Siparişe ödeme ekler. Ödemeler toplamı sipariş toplamına ulaşınca
    /// sipariş kapanır ve masa boşalır. Para üstü dönen sonuçtan okunur.
    /// </summary>
    public OdemeSonucu OdemeAl(int siparisId, IOdemeYontemi yontem, decimal verilenTutar)
    {
        Siparis siparis = SiparisGetir(siparisId);
        DevamEdiyorMu(siparis);

        if (siparis.Kalemler.Count == 0)
            throw new InvalidOperationException("Boş sipariş için ödeme alınamaz.");

        // Nakit mi kart mı olduğuna bakılmadan aynı metot çağrılır (polimorfizm).
        OdemeSonucu sonuc = yontem.Hesapla(siparis.KalanTutar, verilenTutar);

        siparis.Odemeler.Add(new Odeme
        {
            Yontem = yontem.Yontem,
            Tutar = sonuc.SayilanTutar,
            Tarih = _simdi()
        });

        if (siparis.KalanTutar <= 0)
        {
            siparis.Durum = SiparisDurumu.Kapandi;
            siparis.Kapanis = _simdi();
            siparis.Masa!.Durum = MasaDurumu.Bos;
        }
        else
        {
            // Kısmi ödeme alındı: sipariş artık değiştirilemez, kalan tutar beklenir.
            siparis.Durum = SiparisDurumu.HesapIstendi;
            siparis.Masa!.Durum = MasaDurumu.HesapBekliyor;
        }

        _context.SaveChanges();
        return sonuc;
    }

    /// <summary>
    /// Siparişi iptal eder ve düşülen bütün stoğu geri ekler. Sipariş silinmez,
    /// durumu Iptal olur. Ödeme alınmış sipariş iptal edilemez.
    /// </summary>
    public void IptalEt(int siparisId)
    {
        Siparis siparis = SiparisGetir(siparisId);
        DevamEdiyorMu(siparis);
        OdemeAlinmamisOlmali(siparis);

        using var transaction = _context.Database.BeginTransaction();

        foreach (SiparisKalemi kalem in siparis.Kalemler)
        {
            _stokServisi.SatisiGeriAl(kalem.UrunId, kalem.Adet, siparis);
        }

        siparis.Durum = SiparisDurumu.Iptal;
        siparis.Kapanis = _simdi();
        siparis.Masa!.Durum = MasaDurumu.Bos;

        _context.SaveChanges();
        transaction.Commit();
    }

    /// <summary>
    /// Siparişin tahmini hazır olma süresi: kalemler aynı anda hazırlandığı
    /// için en uzun süren kalemin süresi alınır.
    /// </summary>
    public int TahminiHazirlikDk(Siparis siparis)
    {
        if (siparis.Kalemler.Count == 0)
            return 0;

        return siparis.Kalemler.Max(k => k.Urun!.TahminiHazirlikDk(k.Adet));
    }

    private IQueryable<Siparis> SiparisSorgusu()
    {
        return _context.Siparisler
            .Include(s => s.Masa)
            .Include(s => s.Kupon)
            .Include(s => s.Odemeler)
            .Include(s => s.Kalemler)
                .ThenInclude(k => k.Urun);
    }

    /// <summary>Kapanmış ya da iptal edilmiş siparişte işlem yapılamaz.</summary>
    private static void DevamEdiyorMu(Siparis siparis)
    {
        if (siparis.Durum == SiparisDurumu.Kapandi)
            throw new SiparisKapaliException("Sipariş kapanmış, değiştirilemez.");
        if (siparis.Durum == SiparisDurumu.Iptal)
            throw new SiparisKapaliException("Sipariş iptal edilmiş, değiştirilemez.");
    }

    private static void OdemeAlinmamisOlmali(Siparis siparis)
    {
        if (siparis.Odemeler.Count > 0)
            throw new SiparisKapaliException(
                "Siparişe ödeme alınmış. Bu işlem yapılamaz, kalan tutarın ödenmesi gerekir.");
    }

    private static void KalemDegisebilirMi(Siparis siparis)
    {
        DevamEdiyorMu(siparis);
        OdemeAlinmamisOlmali(siparis);

        if (siparis.Durum == SiparisDurumu.HesapIstendi)
            throw new InvalidOperationException(
                "Hesap istenmiş siparişte kalem değiştirilemez. Önce hesabı geri alın.");
    }
}
