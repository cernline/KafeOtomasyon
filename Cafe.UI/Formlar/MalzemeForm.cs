using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid.Views.Grid;

namespace Cafe.UI.Formlar;

/// <summary>
/// Malzemelerin tanımlandığı ve stoklarının yönetildiği ekran.
/// Stok miktarı elle yazılamaz; yalnızca giriş, fire ve sayım işlemleriyle değişir
/// ve her işlem hareket olarak kaydedilir.
/// </summary>
public partial class MalzemeForm : BaseCrudForm
{
    private readonly CafeDbContext _context;
    private readonly CrudController<Malzeme> _kontrol;
    private readonly StokServisi _stokServisi;
    private Malzeme? _secili;

    public MalzemeForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _kontrol = new CrudController<Malzeme>(_context);
        _stokServisi = new StokServisi(_context);

        cmbBirim.Properties.Items.AddRange(new[] { "g", "kg", "ml", "lt", "adet" });

        dxValidationProvider.SetValidationRule(txtAd, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Malzeme adı boş olamaz."
        });
        dxValidationProvider.SetValidationRule(cmbBirim, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Birim seçilmeli."
        });

        // Kritik seviyedeki malzemeler listede kırmızı görünsün.
        gridViewKayitlar.RowStyle += (sender, e) =>
        {
            if (e.RowHandle >= 0 && gridViewKayitlar.GetRow(e.RowHandle) is MalzemeSatiri satir && satir.Kritik)
            {
                e.Appearance.ForeColor = Color.Firebrick;
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        };

        gridViewHareketler.CustomColumnDisplayText += (sender, e) =>
        {
            if (e.Column.FieldName == "Tip" && e.Value is StokHareketTipi tip)
                e.DisplayText = HareketMetni(tip);
        };
    }

    protected override void VerileriYukle()
    {
        gridKayitlar.DataSource = _kontrol.Listele()
            .OrderBy(m => m.Ad)
            .Select(m => new MalzemeSatiri
            {
                Id = m.Id,
                Ad = m.Ad,
                Stok = m.StokMiktari,
                Birim = m.Birim,
                KritikSeviye = m.KritikSeviye,
                Kritik = m.Aktif && m.KritikMi,
                Aktif = m.Aktif
            })
            .ToList();
        gridViewKayitlar.PopulateColumns();
        gridViewKayitlar.Columns["Id"].Visible = false;
        gridViewKayitlar.Columns["Ad"].Caption = "Malzeme";
        gridViewKayitlar.Columns["KritikSeviye"].Caption = "Kritik Seviye";
        gridViewKayitlar.Columns["Kritik"].Caption = "Kritik mi";
        gridViewKayitlar.Columns["Stok"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        gridViewKayitlar.Columns["Stok"].DisplayFormat.FormatString = "0.##";
        gridViewKayitlar.Columns["KritikSeviye"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        gridViewKayitlar.Columns["KritikSeviye"].DisplayFormat.FormatString = "0.##";
    }

    protected override void KaydiGoster(object? kayit)
    {
        _secili = null;
        if (kayit is MalzemeSatiri satir)
            _secili = _context.Malzemeler.Find(satir.Id);

        txtAd.Text = _secili?.Ad ?? string.Empty;
        cmbBirim.Text = _secili?.Birim ?? "g";
        spinKritik.Value = _secili?.KritikSeviye ?? 0;
        chkAktif.Checked = _secili?.Aktif ?? true;
        dxValidationProvider.RemoveControlError(txtAd);
        dxValidationProvider.RemoveControlError(cmbBirim);

        StokBolumunuGoster();
    }

    protected override void KaydiKaydet()
    {
        var yeni = new Malzeme
        {
            Ad = txtAd.Text,
            Birim = cmbBirim.Text,
            KritikSeviye = spinKritik.Value,
            Aktif = chkAktif.Checked
        };

        bool ayniAdVar = _kontrol.Listele()
            .Any(m => m.Ad.ToLower() == yeni.Ad.ToLower() && m.Id != (_secili?.Id ?? 0));
        if (ayniAdVar)
            throw new ArgumentException($"'{yeni.Ad}' adlı bir malzeme zaten var.");

        if (_secili == null)
        {
            // Yeni malzemenin stoğu sıfırdır, ilk stok "Giriş" işlemiyle eklenir.
            _kontrol.Ekle(yeni);
            return;
        }

        _secili.Ad = yeni.Ad;
        _secili.Birim = yeni.Birim;
        _secili.KritikSeviye = yeni.KritikSeviye;
        _secili.Aktif = yeni.Aktif;
        _kontrol.Guncelle(_secili);
    }

    protected override SilmeSonucu SeciliKaydiSil()
    {
        // Reçetede ya da stok hareketinde geçen malzeme pasif yapılır (kural CrudController'da).
        var satir = (MalzemeSatiri)SeciliKayit!;
        return _kontrol.Sil(_context.Malzemeler.Find(satir.Id)!);
    }

    // ---- Stok işlemleri ----

    private void StokBolumunuGoster()
    {
        bool malzemeVar = _secili != null;
        groupStok.Enabled = malzemeVar;
        groupStok.Text = malzemeVar ? $"Stok İşlemi: {_secili!.Ad}" : "Stok İşlemi (önce malzemeyi kaydedin)";
        lblStok.Text = malzemeVar
            ? $"Mevcut stok: {_secili!.StokMiktari:0.##} {_secili.Birim}" + (_secili.KritikMi ? "  (KRİTİK)" : "")
            : "Mevcut stok: -";
        lblStok.Appearance.ForeColor = malzemeVar && _secili!.KritikMi ? Color.Firebrick : Color.Empty;

        gridHareketler.DataSource = malzemeVar ? _stokServisi.Hareketler(_secili!.Id) : null;
        gridViewHareketler.PopulateColumns();
        if (gridViewHareketler.Columns.Count > 0)
        {
            foreach (string gizli in new[] { "Id", "MalzemeId", "Malzeme", "SiparisId", "Siparis" })
                gridViewHareketler.Columns[gizli].Visible = false;
            gridViewHareketler.Columns["Tip"].Caption = "İşlem";
            gridViewHareketler.Columns["Aciklama"].Caption = "Açıklama";
            gridViewHareketler.Columns["Tarih"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            gridViewHareketler.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            gridViewHareketler.Columns["Miktar"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            gridViewHareketler.Columns["Miktar"].DisplayFormat.FormatString = "+0.##;-0.##";
            gridViewHareketler.Columns["Tarih"].VisibleIndex = 0;
            gridViewHareketler.Columns["Tip"].VisibleIndex = 1;
            gridViewHareketler.Columns["Miktar"].VisibleIndex = 2;
            gridViewHareketler.Columns["Aciklama"].VisibleIndex = 3;
            gridViewHareketler.BestFitColumns();
        }

        radioIslem_SelectedIndexChanged(this, EventArgs.Empty);
    }

    private void radioIslem_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Sayımda girilen değer eklenecek miktar değil, rafta sayılan toplam miktardır.
        lblMiktar.Text = radioIslem.SelectedIndex switch
        {
            0 => "Gelen miktar",
            1 => "Fire miktarı",
            _ => "Raftaki toplam"
        };
        lblAciklama.Text = radioIslem.SelectedIndex == 1 ? "Fire nedeni (zorunlu)" : "Açıklama";
    }

    private void btnStokUygula_Click(object sender, EventArgs e)
    {
        if (_secili == null)
            return;

        int id = _secili.Id;
        decimal miktar = spinStokMiktar.Value;
        string aciklama = txtAciklama.Text.Trim();

        try
        {
            switch (radioIslem.SelectedIndex)
            {
                case 0:
                    _stokServisi.StokGirisi(id, miktar, aciklama == "" ? null : aciklama);
                    break;
                case 1:
                    _stokServisi.FireKaydet(id, miktar, aciklama);
                    break;
                default:
                    _stokServisi.SayimDuzelt(id, miktar, aciklama == "" ? null : aciklama);
                    break;
            }

            txtAciklama.Text = "";
            spinStokMiktar.Value = 0;
        }
        catch (YetersizStokException ex)
        {
            _context.ChangeTracker.Clear();
            XtraMessageBox.Show(ex.Message, "Yetersiz Stok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException ex)
        {
            _context.ChangeTracker.Clear();
            string mesaj = ex.ParamName == null
                ? ex.Message
                : ex.Message.Replace($" (Parameter '{ex.ParamName}')", string.Empty);
            XtraMessageBox.Show(mesaj, "Geçersiz Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Listeyi yenileyip aynı malzemeyi tekrar seç.
        VerileriYukle();
        int satir = gridViewKayitlar.LocateByValue("Id", id);
        if (satir >= 0)
            gridViewKayitlar.FocusedRowHandle = satir;
        KaydiGoster(SeciliKayit);
    }

    private static string HareketMetni(StokHareketTipi tip) => tip switch
    {
        StokHareketTipi.Giris => "Giriş",
        StokHareketTipi.Satis => "Satış",
        StokHareketTipi.Iptal => "İptal (geri)",
        StokHareketTipi.Fire => "Fire",
        _ => "Sayım düzeltme"
    };

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }

    /// <summary>Malzeme listesinde gösterilen satır.</summary>
    private class MalzemeSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public decimal Stok { get; set; }
        public string Birim { get; set; } = "";
        public decimal KritikSeviye { get; set; }
        public bool Kritik { get; set; }
        public bool Aktif { get; set; }
    }
}
