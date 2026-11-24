using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using DevExpress.XtraEditors.DXErrorProvider;

namespace Cafe.UI.Formlar;

/// <summary>İndirim kuponlarının tanımlandığı ekran.</summary>
public partial class KuponForm : BaseCrudForm
{
    private readonly CafeDbContext _context;
    private readonly CrudController<Kupon> _kontrol;
    private Kupon? _secili;

    public KuponForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _kontrol = new CrudController<Kupon>(_context);

        dxValidationProvider.SetValidationRule(txtKod, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Kupon kodu boş olamaz."
        });
        dxValidationProvider.SetValidationRule(dateBitis, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Bitiş tarihi seçilmeli."
        });
    }

    protected override void VerileriYukle()
    {
        gridKayitlar.DataSource = _kontrol.Listele();
        gridViewKayitlar.PopulateColumns();
        gridViewKayitlar.Columns["Id"].Visible = false;
        gridViewKayitlar.Columns["Kod"].Caption = "Kupon Kodu";
        gridViewKayitlar.Columns["Oran"].Caption = "İndirim";
        gridViewKayitlar.Columns["Oran"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        gridViewKayitlar.Columns["Oran"].DisplayFormat.FormatString = "P0";
        gridViewKayitlar.Columns["BitisTarihi"].Caption = "Bitiş Tarihi";
        gridViewKayitlar.Columns["BitisTarihi"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        gridViewKayitlar.Columns["BitisTarihi"].DisplayFormat.FormatString = "dd.MM.yyyy";
    }

    protected override void KaydiGoster(object? kayit)
    {
        _secili = kayit as Kupon;
        txtKod.Text = _secili?.Kod ?? string.Empty;
        spinOran.Value = _secili != null ? _secili.Oran * 100 : 10;
        dateBitis.DateTime = _secili?.BitisTarihi ?? DateTime.Today.AddMonths(1);
        chkAktif.Checked = _secili?.Aktif ?? true;
        dxValidationProvider.RemoveControlError(txtKod);
        dxValidationProvider.RemoveControlError(dateBitis);
    }

    protected override void KaydiKaydet()
    {
        // Değerler önce yeni bir nesnede denenir; hatalıysa seçili kayıt yarım değişmez.
        var yeni = new Kupon
        {
            Kod = txtKod.Text,
            Oran = spinOran.Value / 100,
            BitisTarihi = dateBitis.DateTime.Date,
            Aktif = chkAktif.Checked
        };

        bool ayniKodVar = _kontrol.Listele().Any(k => k.Kod == yeni.Kod && k.Id != (_secili?.Id ?? 0));
        if (ayniKodVar)
            throw new ArgumentException($"'{yeni.Kod}' kodlu bir kupon zaten var.");

        if (_secili == null)
        {
            _kontrol.Ekle(yeni);
        }
        else
        {
            _secili.Kod = yeni.Kod;
            _secili.Oran = yeni.Oran;
            _secili.BitisTarihi = yeni.BitisTarihi;
            _secili.Aktif = yeni.Aktif;
            _kontrol.Guncelle(_secili);
        }
    }

    protected override SilmeSonucu SeciliKaydiSil()
    {
        return _kontrol.Sil((Kupon)SeciliKayit!);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }
}
