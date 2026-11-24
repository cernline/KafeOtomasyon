using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using Microsoft.EntityFrameworkCore;

namespace Cafe.UI.Formlar;

/// <summary>
/// Menüdeki ürünlerin tanımlandığı ekran. Ürün türü (içecek, yemek, tatlı) ilk kayıtta
/// seçilir; kayıttan sonra değiştirilemez çünkü her tür ayrı bir alt sınıftır.
/// Alt kısımda ürünün reçetesi (hangi malzemeden ne kadar) düzenlenir.
/// </summary>
public partial class UrunForm : BaseCrudForm
{
    private readonly CafeDbContext _context;
    private readonly CrudController<Urun> _kontrol;
    private Urun? _secili;

    public UrunForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _kontrol = new CrudController<Urun>(_context);

        cmbTip.Properties.Items.AddRange(new[] { "İçecek", "Yemek", "Tatlı" });
        cmbBoy.Properties.Items.AddRange(new[] { "Küçük", "Orta", "Büyük" });

        chkAlerjen.Properties.Items.Add(Alerjen.Sut, "Süt");
        chkAlerjen.Properties.Items.Add(Alerjen.Gluten, "Gluten");
        chkAlerjen.Properties.Items.Add(Alerjen.Kuruyemis, "Kuruyemiş");
        chkAlerjen.Properties.Items.Add(Alerjen.Yumurta, "Yumurta");

        dxValidationProvider.SetValidationRule(txtAd, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Ürün adı boş olamaz."
        });
        dxValidationProvider.SetValidationRule(lookUpKategori, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Kategori seçilmeli."
        });
    }

    protected override void VerileriYukle()
    {
        lookUpKategori.Properties.DataSource = _context.Kategoriler.Where(k => k.Aktif).OrderBy(k => k.Ad).ToList();
        lookUpKategori.Properties.DisplayMember = "Ad";
        lookUpKategori.Properties.ValueMember = "Id";
        lookUpKategori.Properties.PopulateColumns();
        lookUpKategori.Properties.Columns["Id"].Visible = false;
        lookUpKategori.Properties.Columns["Aktif"].Visible = false;

        lookUpMalzeme.Properties.DataSource = _context.Malzemeler.Where(m => m.Aktif).OrderBy(m => m.Ad).ToList();
        lookUpMalzeme.Properties.DisplayMember = "Ad";
        lookUpMalzeme.Properties.ValueMember = "Id";
        lookUpMalzeme.Properties.Columns.Clear();
        lookUpMalzeme.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Malzeme"));
        lookUpMalzeme.Properties.Columns.Add(new LookUpColumnInfo("Birim", "Birim"));

        // Listede ürünün kendisi yerine okunur bir satır gösterilir (kategori adı, tür adı).
        List<Urun> urunler = _context.Urunler.Include(u => u.Kategori).OrderBy(u => u.Ad).ToList();
        gridKayitlar.DataSource = urunler.Select(u => new UrunSatiri
        {
            Id = u.Id,
            Ad = u.Ad,
            Tur = TurMetni(u.Tip),
            Kategori = u.Kategori?.Ad ?? "",
            Fiyat = u.Fiyat,
            Sure = u.HazirlamaSuresi,
            Aktif = u.Aktif
        }).ToList();
        gridViewKayitlar.PopulateColumns();
        gridViewKayitlar.Columns["Id"].Visible = false;
        gridViewKayitlar.Columns["Ad"].Caption = "Ürün";
        gridViewKayitlar.Columns["Tur"].Caption = "Tür";
        gridViewKayitlar.Columns["Fiyat"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        gridViewKayitlar.Columns["Fiyat"].DisplayFormat.FormatString = "N2";
        gridViewKayitlar.Columns["Sure"].Caption = "Süre (dk)";
    }

    protected override void KaydiGoster(object? kayit)
    {
        _secili = null;
        if (kayit is UrunSatiri satir)
            _secili = _context.Urunler.Find(satir.Id);

        cmbTip.SelectedIndex = _secili == null ? 0 : (int)_secili.Tip - 1;
        cmbTip.Enabled = _secili == null; // tür sonradan değişmez
        txtAd.Text = _secili?.Ad ?? string.Empty;
        lookUpKategori.EditValue = _secili?.KategoriId;
        spinFiyat.Value = _secili?.Fiyat ?? 0;
        spinSure.Value = _secili?.HazirlamaSuresi ?? 5;
        chkAktif.Checked = _secili?.Aktif ?? true;
        AlerjenleriGoster(_secili?.Alerjenler ?? Alerjen.Yok);

        if (_secili is Icecek icecek)
        {
            cmbBoy.SelectedIndex = (int)icecek.Boy;
            chkSicak.Checked = icecek.SicakMi;
        }
        else
        {
            cmbBoy.SelectedIndex = 1;
            chkSicak.Checked = true;
        }

        IcecekAlanlariniAyarla();
        ReceteyiGoster();
        dxValidationProvider.RemoveControlError(txtAd);
        dxValidationProvider.RemoveControlError(lookUpKategori);
    }

    protected override void KaydiKaydet()
    {
        // Değerler önce yeni bir nesnede denenir; hatalıysa seçili kayıt yarım değişmez.
        Urun yeni = YeniUrunOlustur(cmbTip.SelectedIndex);
        yeni.Ad = txtAd.Text;
        yeni.Fiyat = spinFiyat.Value;
        yeni.HazirlamaSuresi = Convert.ToInt32(spinSure.Value);
        yeni.KategoriId = (int)lookUpKategori.EditValue;
        yeni.Alerjenler = SecilenAlerjenler();
        yeni.Aktif = chkAktif.Checked;

        if (yeni is Icecek yeniIcecek)
        {
            yeniIcecek.Boy = (IcecekBoyu)cmbBoy.SelectedIndex;
            yeniIcecek.SicakMi = chkSicak.Checked;
        }

        if (_secili == null)
        {
            _kontrol.Ekle(yeni);
            return;
        }

        _secili.Ad = yeni.Ad;
        _secili.Fiyat = yeni.Fiyat;
        _secili.HazirlamaSuresi = yeni.HazirlamaSuresi;
        _secili.KategoriId = yeni.KategoriId;
        _secili.Alerjenler = yeni.Alerjenler;
        _secili.Aktif = yeni.Aktif;

        if (_secili is Icecek icecek && yeni is Icecek y)
        {
            icecek.Boy = y.Boy;
            icecek.SicakMi = y.SicakMi;
        }

        _kontrol.Guncelle(_secili);
    }

    protected override SilmeSonucu SeciliKaydiSil()
    {
        // Satılmış ürün silinmez, pasif yapılır (kural CrudController'da).
        var satir = (UrunSatiri)SeciliKayit!;
        Urun urun = _context.Urunler.Find(satir.Id)!;
        return _kontrol.Sil(urun);
    }

    // ---- Reçete ----

    private void ReceteyiGoster()
    {
        bool urunVar = _secili != null;
        groupRecete.Text = urunVar ? $"Reçete: {_secili!.Ad}" : "Reçete (önce ürünü kaydedin)";
        lookUpMalzeme.Enabled = urunVar;
        spinMiktar.Enabled = urunVar;
        btnReceteEkle.Enabled = urunVar;
        btnReceteCikar.Enabled = urunVar;

        if (!urunVar)
        {
            gridRecete.DataSource = null;
            return;
        }

        gridRecete.DataSource = _context.UrunMalzemeleri
            .Include(r => r.Malzeme)
            .Where(r => r.UrunId == _secili!.Id)
            .ToList()
            .Select(r => new ReceteSatiri
            {
                MalzemeId = r.MalzemeId,
                Malzeme = r.Malzeme!.Ad,
                Miktar = r.Miktar,
                Birim = r.Malzeme.Birim
            })
            .ToList();
        gridViewRecete.PopulateColumns();
        gridViewRecete.Columns["MalzemeId"].Visible = false;
        gridViewRecete.Columns["Miktar"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        gridViewRecete.Columns["Miktar"].DisplayFormat.FormatString = "0.##";
    }

    private void btnReceteEkle_Click(object sender, EventArgs e)
    {
        if (_secili == null)
            return;

        if (lookUpMalzeme.EditValue == null)
        {
            XtraMessageBox.Show("Önce malzeme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            int malzemeId = (int)lookUpMalzeme.EditValue;
            UrunMalzeme? satir = _context.UrunMalzemeleri.Find(_secili.Id, malzemeId);

            // Malzeme reçetede zaten varsa yeni satır eklenmez, miktarı değiştirilir.
            if (satir == null)
            {
                satir = new UrunMalzeme { UrunId = _secili.Id, MalzemeId = malzemeId, Miktar = spinMiktar.Value };
                _context.UrunMalzemeleri.Add(satir);
            }
            else
            {
                satir.Miktar = spinMiktar.Value;
            }

            _context.SaveChanges();
            ReceteyiGoster();
        }
        catch (ArgumentException ex)
        {
            _context.ChangeTracker.Clear();
            XtraMessageBox.Show(ex.Message.Replace($" (Parameter '{ex.ParamName}')", ""), "Geçersiz Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            KaydiGoster(SeciliKayit);
        }
    }

    private void btnReceteCikar_Click(object sender, EventArgs e)
    {
        if (_secili == null || gridViewRecete.GetFocusedRow() is not ReceteSatiri satir)
        {
            XtraMessageBox.Show("Reçeteden çıkarılacak malzemeyi seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        UrunMalzeme? kayit = _context.UrunMalzemeleri.Find(_secili.Id, satir.MalzemeId);
        if (kayit != null)
        {
            _context.UrunMalzemeleri.Remove(kayit);
            _context.SaveChanges();
        }
        ReceteyiGoster();
    }

    // ---- Yardımcılar ----

    private void cmbTip_SelectedIndexChanged(object sender, EventArgs e)
    {
        IcecekAlanlariniAyarla();
    }

    /// <summary>Boy ve sıcak/soğuk yalnızca içeceklerde vardır.</summary>
    private void IcecekAlanlariniAyarla()
    {
        bool icecekMi = cmbTip.SelectedIndex == 0;
        lblBoy.Visible = icecekMi;
        cmbBoy.Visible = icecekMi;
        chkSicak.Visible = icecekMi;
    }

    private static Urun YeniUrunOlustur(int turIndeksi) => turIndeksi switch
    {
        0 => new Icecek(),
        1 => new Yemek(),
        _ => new Tatli()
    };

    private static string TurMetni(UrunTipi tip) => tip switch
    {
        UrunTipi.Icecek => "İçecek",
        UrunTipi.Yemek => "Yemek",
        _ => "Tatlı"
    };

    private void AlerjenleriGoster(Alerjen alerjenler)
    {
        foreach (CheckedListBoxItem item in chkAlerjen.Properties.Items)
            item.CheckState = alerjenler.HasFlag((Alerjen)item.Value) ? CheckState.Checked : CheckState.Unchecked;
        chkAlerjen.RefreshEditValue();
    }

    private Alerjen SecilenAlerjenler()
    {
        Alerjen sonuc = Alerjen.Yok;
        foreach (CheckedListBoxItem item in chkAlerjen.Properties.Items)
        {
            if (item.CheckState == CheckState.Checked)
                sonuc |= (Alerjen)item.Value;
        }
        return sonuc;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }

    /// <summary>Ürün listesinde gösterilen satır.</summary>
    private class UrunSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string Tur { get; set; } = "";
        public string Kategori { get; set; } = "";
        public decimal Fiyat { get; set; }
        public int Sure { get; set; }
        public bool Aktif { get; set; }
    }

    /// <summary>Reçete listesinde gösterilen satır.</summary>
    private class ReceteSatiri
    {
        public int MalzemeId { get; set; }
        public string Malzeme { get; set; } = "";
        public decimal Miktar { get; set; }
        public string Birim { get; set; } = "";
    }
}
