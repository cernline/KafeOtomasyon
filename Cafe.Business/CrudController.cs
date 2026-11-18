using Cafe.Data;
using Cafe.Data.Repositories;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;
using Cafe.Models.Interfaces;

namespace Cafe.Business;

/// <summary>
/// Basit ekle / listele / güncelle / sil işlemlerini yapan ortak sınıf.
/// Silme ve pasifleştirme kuralı yalnızca burada uygulanır, böylece
/// bütün ekranlar aynı kurala uyar.
/// </summary>
public class CrudController<T> where T : class, IPasiflestirilebilir
{
    private readonly CafeDbContext _context;
    private readonly IRepository<T> _repository;

    public CrudController(CafeDbContext context)
    {
        _context = context;
        _repository = new Repository<T>(context);
    }

    /// <summary>Kayıtları listeler. sadeceAktif verilirse pasif kayıtlar gelmez.</summary>
    public List<T> Listele(bool sadeceAktif = false)
    {
        if (sadeceAktif)
            return _repository.Bul(k => k.Aktif);

        return _repository.HepsiniGetir();
    }

    public T? Getir(int id) => _repository.IdIleGetir(id);

    public void Ekle(T kayit)
    {
        _repository.Ekle(kayit);
        _repository.Kaydet();
    }

    public void Guncelle(T kayit)
    {
        _repository.Guncelle(kayit);
        _repository.Kaydet();
    }

    /// <summary>
    /// Kaydı siler. Kayıt başka bir tabloda kullanılıyorsa silmek yerine pasif yapar.
    /// Silinmesi de pasifleştirilmesi de uygun değilse SilmeEngellendiException fırlatır.
    /// </summary>
    public SilmeSonucu Sil(T kayit)
    {
        EngelKontrol(kayit);

        if (ReferansVarMi(kayit))
        {
            kayit.Aktif = false;
            _repository.Guncelle(kayit);
            _repository.Kaydet();
            return SilmeSonucu.Pasiflestirildi;
        }

        _repository.Sil(kayit);
        _repository.Kaydet();
        return SilmeSonucu.Silindi;
    }

    /// <summary>Ne silinebilen ne pasifleştirilebilen durumları kontrol eder.</summary>
    private void EngelKontrol(T kayit)
    {
        if (kayit is Kategori kategori)
        {
            bool aktifUrunVar = _context.Urunler.Any(u => u.KategoriId == kategori.Id && u.Aktif);
            if (aktifUrunVar)
                throw new SilmeEngellendiException(
                    $"'{kategori.Ad}' kategorisinde aktif ürün var. Önce ürünleri başka kategoriye taşıyın.");
        }
        else if (kayit is Malzeme malzeme)
        {
            bool aktifUrundeKullaniliyor = _context.UrunMalzemeleri
                .Any(r => r.MalzemeId == malzeme.Id && r.Urun!.Aktif);
            if (aktifUrundeKullaniliyor)
                throw new SilmeEngellendiException(
                    $"'{malzeme.Ad}' aktif bir ürünün reçetesinde kullanılıyor, silinemez.");
        }
        else if (kayit is Masa masa)
        {
            if (masa.Durum != MasaDurumu.Bos)
                throw new SilmeEngellendiException(
                    $"Masa {masa.No} boş değil. Masa yalnızca boşken silinebilir.");
        }
    }

    /// <summary>Kayda başka bir tablodan bağlı satır var mı?</summary>
    private bool ReferansVarMi(T kayit)
    {
        int id = kayit.Id;

        switch (kayit)
        {
            case Kategori:
                return _context.Urunler.Any(u => u.KategoriId == id);

            case Urun:
                // Ürünün kendi reçete satırları referans sayılmaz, ürünle birlikte silinir.
                return _context.SiparisKalemleri.Any(k => k.UrunId == id);

            case Malzeme:
                return _context.UrunMalzemeleri.Any(r => r.MalzemeId == id)
                    || _context.StokHareketleri.Any(h => h.MalzemeId == id);

            case Masa:
                return _context.Siparisler.Any(s => s.MasaId == id);

            case Personel:
                return _context.Siparisler.Any(s => s.PersonelId == id);

            case Musteri:
                return _context.Siparisler.Any(s => s.MusteriId == id);

            case Kupon:
                return _context.Siparisler.Any(s => s.KuponId == id);

            default:
                return false;
        }
    }
}
