using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using DevExpress.XtraEditors.DXErrorProvider;

namespace Cafe.UI.Formlar;

/// <summary>Kayıtlı müşterilerin tutulduğu ekran.</summary>
public partial class MusteriForm : BaseCrudForm
{
    private readonly CafeDbContext _context;
    private readonly CrudController<Musteri> _kontrol;
    private Musteri? _secili;

    public MusteriForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _kontrol = new CrudController<Musteri>(_context);

        dxValidationProvider.SetValidationRule(txtAd, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Müşteri adı boş olamaz."
        });
    }

    protected override void VerileriYukle()
    {
        gridKayitlar.DataSource = _kontrol.Listele();
        gridViewKayitlar.PopulateColumns();
        gridViewKayitlar.Columns["Id"].Visible = false;
        gridViewKayitlar.Columns["Ad"].Caption = "Ad Soyad";
    }

    protected override void KaydiGoster(object? kayit)
    {
        _secili = kayit as Musteri;
        txtAd.Text = _secili?.Ad ?? string.Empty;
        txtTelefon.Text = _secili?.Telefon ?? string.Empty;
        chkAktif.Checked = _secili?.Aktif ?? true;
        dxValidationProvider.RemoveControlError(txtAd);
    }

    protected override void KaydiKaydet()
    {
        // Telefon kontrolü Musteri sınıfında; hatalıysa ArgumentException gelir ve mesaj gösterilir.
        var yeni = new Musteri
        {
            Ad = txtAd.Text,
            Telefon = txtTelefon.Text,
            Aktif = chkAktif.Checked
        };

        if (_secili == null)
        {
            _kontrol.Ekle(yeni);
        }
        else
        {
            _secili.Ad = yeni.Ad;
            _secili.Telefon = yeni.Telefon;
            _secili.Aktif = yeni.Aktif;
            _kontrol.Guncelle(_secili);
        }
    }

    protected override SilmeSonucu SeciliKaydiSil()
    {
        return _kontrol.Sil((Musteri)SeciliKayit!);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }
}
