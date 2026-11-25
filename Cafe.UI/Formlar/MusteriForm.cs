using Cafe.Business;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using DevExpress.XtraEditors.DXErrorProvider;
using Microsoft.EntityFrameworkCore;

namespace Cafe.UI.Formlar;

/// <summary>Kayıtlı müşterilerin tutulduğu ekran. Seçilen müşterinin geçmiş siparişleri altta görünür.</summary>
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

        GecmisSiparisleriGoster();
    }

    /// <summary>Seçili müşterinin geçmiş siparişlerini alttaki tabloda gösterir (ana kayıt - detay).</summary>
    private void GecmisSiparisleriGoster()
    {
        if (_secili == null || _secili.Id == 0)
        {
            groupSiparisler.Text = "Geçmiş Siparişler";
            gridSiparisler.DataSource = null;
            lblOzet.Text = "Müşteri seçilmedi.";
            return;
        }

        List<Siparis> siparisler = _context.Siparisler
            .Include(s => s.Masa)
            .Include(s => s.Personel)
            .Where(s => s.MusteriId == _secili.Id)
            .OrderByDescending(s => s.Acilis)
            .ToList();

        groupSiparisler.Text = $"Geçmiş Siparişler: {_secili.Ad}";
        gridSiparisler.DataSource = siparisler.Select(s => new SiparisSatiri
        {
            Tarih = s.Acilis,
            Masa = s.Masa != null ? $"Masa {s.Masa.No}" : "",
            Garson = s.Personel?.Ad ?? "",
            Durum = DurumMetni(s.Durum),
            Toplam = s.Toplam
        }).ToList();
        gridViewSiparisler.PopulateColumns();
        gridViewSiparisler.Columns["Tarih"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        gridViewSiparisler.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        gridViewSiparisler.Columns["Toplam"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        gridViewSiparisler.Columns["Toplam"].DisplayFormat.FormatString = "N2";
        gridViewSiparisler.BestFitColumns();

        // Harcamaya yalnızca ödemesi tamamlanmış siparişler sayılır, iptaller sayılmaz.
        List<Siparis> kapananlar = siparisler.Where(s => s.Durum == SiparisDurumu.Kapandi).ToList();
        lblOzet.Text = siparisler.Count == 0
            ? "Bu müşterinin henüz siparişi yok."
            : $"{siparisler.Count} sipariş, kapanan siparişlerde toplam {kapananlar.Sum(s => s.Toplam):N2} ₺";
    }

    private static string DurumMetni(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.HesapIstendi => "Hesap istendi",
        SiparisDurumu.Kapandi => "Kapandı",
        SiparisDurumu.Iptal => "İptal",
        _ => "Açık"
    };

    /// <summary>Geçmiş siparişler tablosunda gösterilen satır.</summary>
    private class SiparisSatiri
    {
        public DateTime Tarih { get; set; }
        public string Masa { get; set; } = "";
        public string Garson { get; set; } = "";
        public string Durum { get; set; } = "";
        public decimal Toplam { get; set; }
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
