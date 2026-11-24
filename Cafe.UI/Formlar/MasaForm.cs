using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;

namespace Cafe.UI.Formlar;

/// <summary>
/// Masaların tanımlandığı ekran. Masanın durumu (boş/dolu) burada değiştirilemez,
/// onu yalnızca sipariş işlemleri değiştirir.
/// </summary>
public partial class MasaForm : BaseCrudForm
{
    private readonly CafeDbContext _context;
    private readonly CrudController<Masa> _kontrol;
    private Masa? _secili;

    public MasaForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _kontrol = new CrudController<Masa>(_context);

        // Listede enum adı (HesapBekliyor) yerine okunur metin görünsün.
        gridViewKayitlar.CustomColumnDisplayText += (sender, e) =>
        {
            if (e.Column.FieldName == "Durum" && e.Value is MasaDurumu durum)
                e.DisplayText = DurumMetni(durum);
        };
    }

    protected override void VerileriYukle()
    {
        gridKayitlar.DataSource = _kontrol.Listele().OrderBy(m => m.No).ToList();
        gridViewKayitlar.PopulateColumns();
        gridViewKayitlar.Columns["Id"].Visible = false;
        gridViewKayitlar.Columns["No"].Caption = "Masa No";
    }

    protected override void KaydiGoster(object? kayit)
    {
        _secili = kayit as Masa;
        spinNo.Value = _secili?.No ?? SiradakiNo();
        spinKapasite.Value = _secili?.Kapasite ?? 4;
        chkAktif.Checked = _secili?.Aktif ?? true;
        lblDurum.Text = "Durum: " + (_secili == null ? "Boş" : DurumMetni(_secili.Durum));
    }

    protected override void KaydiKaydet()
    {
        var yeni = new Masa
        {
            No = Convert.ToInt32(spinNo.Value),
            Kapasite = Convert.ToInt32(spinKapasite.Value),
            Aktif = chkAktif.Checked
        };

        bool ayniNoVar = _kontrol.Listele().Any(m => m.No == yeni.No && m.Id != (_secili?.Id ?? 0));
        if (ayniNoVar)
            throw new ArgumentException($"{yeni.No} numaralı bir masa zaten var.");

        if (_secili == null)
        {
            _kontrol.Ekle(yeni);
            return;
        }

        // Üzerinde sipariş olan masa kullanımdan kaldırılırsa sipariş ortada kalır.
        if (!yeni.Aktif && _secili.Durum != MasaDurumu.Bos)
            throw new ArgumentException($"Masa {_secili.No} şu an dolu, pasif yapılamaz. Önce hesabı kapatın.");

        _secili.No = yeni.No;
        _secili.Kapasite = yeni.Kapasite;
        _secili.Aktif = yeni.Aktif;
        _kontrol.Guncelle(_secili);
    }

    protected override SilmeSonucu SeciliKaydiSil()
    {
        // Dolu masa silinemez, siparişi olmuş masa pasif yapılır (kural CrudController'da).
        return _kontrol.Sil((Masa)SeciliKayit!);
    }

    /// <summary>Yeni masa için en büyük numaranın bir fazlasını önerir.</summary>
    private int SiradakiNo()
    {
        List<Masa> masalar = _kontrol.Listele();
        return masalar.Count == 0 ? 1 : masalar.Max(m => m.No) + 1;
    }

    private static string DurumMetni(MasaDurumu durum) => durum switch
    {
        MasaDurumu.Dolu => "Dolu",
        MasaDurumu.HesapBekliyor => "Hesap bekliyor",
        _ => "Boş"
    };

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }
}
