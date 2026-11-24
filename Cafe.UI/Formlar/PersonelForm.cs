using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using DevExpress.XtraEditors.DXErrorProvider;

namespace Cafe.UI.Formlar;

/// <summary>Kafe çalışanlarının (garson, kasiyer vb.) tutulduğu ekran.</summary>
public partial class PersonelForm : BaseCrudForm
{
    private readonly CafeDbContext _context;
    private readonly CrudController<Personel> _kontrol;
    private Personel? _secili;

    public PersonelForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _kontrol = new CrudController<Personel>(_context);

        dxValidationProvider.SetValidationRule(txtAd, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Personel adı boş olamaz."
        });
        dxValidationProvider.SetValidationRule(cmbRol, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Görev seçilmeli."
        });
    }

    protected override void VerileriYukle()
    {
        gridKayitlar.DataSource = _kontrol.Listele();
        gridViewKayitlar.PopulateColumns();
        gridViewKayitlar.Columns["Id"].Visible = false;
        gridViewKayitlar.Columns["Ad"].Caption = "Ad Soyad";
        gridViewKayitlar.Columns["Rol"].Caption = "Görevi";
    }

    protected override void KaydiGoster(object? kayit)
    {
        _secili = kayit as Personel;
        txtAd.Text = _secili?.Ad ?? string.Empty;
        cmbRol.Text = _secili?.Rol ?? "Garson";
        chkAktif.Checked = _secili?.Aktif ?? true;
        dxValidationProvider.RemoveControlError(txtAd);
        dxValidationProvider.RemoveControlError(cmbRol);
    }

    protected override void KaydiKaydet()
    {
        var yeni = new Personel
        {
            Ad = txtAd.Text,
            Rol = cmbRol.Text,
            Aktif = chkAktif.Checked
        };

        if (_secili == null)
        {
            _kontrol.Ekle(yeni);
        }
        else
        {
            _secili.Ad = yeni.Ad;
            _secili.Rol = yeni.Rol;
            _secili.Aktif = yeni.Aktif;
            _kontrol.Guncelle(_secili);
        }
    }

    protected override SilmeSonucu SeciliKaydiSil()
    {
        // Sipariş almış personel silinmez, pasif yapılır (kural CrudController'da).
        return _kontrol.Sil((Personel)SeciliKayit!);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }
}
