using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using DevExpress.XtraEditors.DXErrorProvider;

namespace Cafe.UI.Formlar;

/// <summary>Kategori ekleme, düzenleme ve silme ekranı.</summary>
public partial class KategoriForm : BaseCrudForm
{
    private readonly CafeDbContext _context;
    private readonly CrudController<Kategori> _kontrol;
    private Kategori? _secili;

    public KategoriForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _kontrol = new CrudController<Kategori>(_context);

        // Ad alanı boş bırakılamaz.
        var bosOlamaz = new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Kategori adı boş olamaz."
        };
        dxValidationProvider.SetValidationRule(txtAd, bosOlamaz);
    }

    protected override void VerileriYukle()
    {
        gridKayitlar.DataSource = _kontrol.Listele();
        gridViewKayitlar.PopulateColumns();
        gridViewKayitlar.Columns["Id"].Visible = false;
        gridViewKayitlar.Columns["Ad"].Caption = "Kategori Adı";
    }

    protected override void KaydiGoster(object? kayit)
    {
        _secili = kayit as Kategori;
        txtAd.Text = _secili?.Ad ?? string.Empty;
        chkAktif.Checked = _secili?.Aktif ?? true;
        dxValidationProvider.RemoveControlError(txtAd);
    }

    protected override void KaydiKaydet()
    {
        if (_secili == null)
        {
            _kontrol.Ekle(new Kategori { Ad = txtAd.Text, Aktif = chkAktif.Checked });
        }
        else
        {
            _secili.Ad = txtAd.Text;
            _secili.Aktif = chkAktif.Checked;
            _kontrol.Guncelle(_secili);
        }
    }

    protected override SilmeSonucu SeciliKaydiSil()
    {
        return _kontrol.Sil((Kategori)SeciliKayit!);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }
}
