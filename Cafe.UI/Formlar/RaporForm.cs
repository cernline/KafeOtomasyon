using Cafe.Business.Raporlar;
using Cafe.Business.YapayZeka;
using Cafe.Data;
using Cafe.UI.Raporlar;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace Cafe.UI.Formlar;

/// <summary>
/// Rapor ekranı: seçilen tarih aralığının cirosu, sipariş ve iptal sayısı,
/// saatlik yoğunluk grafiği, en çok satan ürünler grafiği ve doğal dille soru soran rapor asistanı.
/// Bütün hesaplar RaporServisi'nde, form yalnızca sonucu gösterir.
/// </summary>
public partial class RaporForm : XtraForm
{
    private readonly CafeDbContext _context;
    private readonly RaporServisi _servis;

    public RaporForm()
    {
        InitializeComponent();

        _context = Uygulama.YeniContext();
        _servis = new RaporServisi(_context);
    }

    private void RaporForm_Load(object sender, EventArgs e)
    {
        if (DesignMode)
            return;

        // Açılışta son 7 gün gösterilir.
        dateBitis.DateTime = DateTime.Today;
        dateBaslangic.DateTime = DateTime.Today.AddDays(-6);

        RaporuGoster();
    }

    private void btnGoster_Click(object sender, EventArgs e)
    {
        RaporuGoster();
    }

    /// <summary>
    /// Bitiş tarihindeki günün kapanış raporunu önizlemede açar. Tek gün için
    /// başlangıç ve bitiş aynı seçilir; aralık seçiliyse son gün alınır.
    /// </summary>
    private void btnGunSonu_Click(object sender, EventArgs e)
    {
        DateTime gun = dateBitis.DateTime.Date;
        try
        {
            GunSonuOzeti ozet = _servis.GunSonu(gun);
            // Önizleme penceresi kapanınca rapor nesnesi de bırakılır.
            using var rapor = new GunSonuRaporu(ozet);
            RaporYardimcisi.Onizle(rapor, $"Gün Sonu Raporu - {gun:dd.MM.yyyy}");
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Gün sonu raporu hazırlanamadı.\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Seçilen aralık için özet kutularını ve iki grafiği doldurur.</summary>
    private void RaporuGoster()
    {
        DateTime baslangic = dateBaslangic.DateTime.Date;
        DateTime bitis = dateBitis.DateTime.Date;

        if (bitis < baslangic)
        {
            XtraMessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            lblCiro.Text = $"Ciro\n{_servis.Ciro(baslangic, bitis):N2} ₺";
            lblSiparis.Text = $"Kapanan sipariş\n{_servis.KapananSiparisSayisi(baslangic, bitis)}";
            lblIptal.Text = $"İptal edilen\n{_servis.IptalSayisi(baslangic, bitis)}";

            YogunlukGrafiginiDoldur(baslangic, bitis);
            EnCokSatanGrafiginiDoldur(baslangic, bitis);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Rapor hazırlanamadı.\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Saatlik yoğunluk çubuk grafiği: her saatte açılan sipariş sayısı.
    /// İlk ve son sipariş saati arasındaki boş saatler de 0 ile gösterilir,
    /// yoksa grafik arada hiç boşluk yokmuş gibi görünür.
    /// </summary>
    private void YogunlukGrafiginiDoldur(DateTime baslangic, DateTime bitis)
    {
        chartYogunluk.Series.Clear();
        chartYogunluk.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

        List<SaatlikYogunluk> yogunluklar = _servis.SaatlikYogunluklar(baslangic, bitis);
        // Seri eklenmezse grafik "sipariş yok" yazısını gösterir.
        if (yogunluklar.Count == 0)
            return;

        int ilkSaat = yogunluklar.First().Saat;
        int sonSaat = yogunluklar.Last().Saat;
        var satirlar = new List<SaatlikYogunluk>();
        for (int saat = ilkSaat; saat <= sonSaat; saat++)
        {
            SaatlikYogunluk? bulunan = yogunluklar.FirstOrDefault(y => y.Saat == saat);
            satirlar.Add(bulunan ?? new SaatlikYogunluk { Saat = saat, SiparisSayisi = 0 });
        }

        var seri = new Series("Sipariş sayısı", ViewType.Bar);
        seri.DataSource = satirlar.Select(y => new { Saat = $"{y.Saat:00}:00", y.SiparisSayisi }).ToList();
        seri.ArgumentScaleType = ScaleType.Qualitative;
        seri.ArgumentDataMember = "Saat";
        seri.ValueDataMembers.AddRange("SiparisSayisi");
        seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
        chartYogunluk.Series.Add(seri);

        // Sipariş sayısı tam sayıdır; eksende 0,2 gibi kesirli çizgiler çıkmasın.
        int enBuyuk = satirlar.Max(y => y.SiparisSayisi);
        var diyagram = (XYDiagram)chartYogunluk.Diagram;
        diyagram.AxisY.NumericScaleOptions.AutoGrid = false;
        diyagram.AxisY.NumericScaleOptions.GridSpacing = Math.Max(1, enBuyuk / 10);
    }

    /// <summary>En çok satan 5 ürünün adetlerini pasta grafikte gösterir.</summary>
    private void EnCokSatanGrafiginiDoldur(DateTime baslangic, DateTime bitis)
    {
        chartEnCokSatanlar.Series.Clear();
        // Dilimlerin üstünde ad ve adet yazdığı için ayrıca gösterge gerekmiyor.
        chartEnCokSatanlar.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

        List<UrunSatisi> urunler = _servis.EnCokSatanlar(baslangic, bitis, 5);
        if (urunler.Count == 0)
            return;

        var seri = new Series("Adet", ViewType.Pie);
        seri.DataSource = urunler;
        seri.ArgumentScaleType = ScaleType.Qualitative;
        seri.ArgumentDataMember = "UrunAdi";
        seri.ValueDataMembers.AddRange("Adet");
        seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
        // Dilimin üstünde ürün adı ve adet yazsın.
        seri.Label.TextPattern = "{A}: {V}";
        chartEnCokSatanlar.Series.Add(seri);
    }

    /// <summary>
    /// Rapor asistanı: soruyu yapay zeka (tür, gün sayısı, limit) niyetine çevirir,
    /// kod bu niyeti doğrular ve RaporServisi ile hesaplar. Bekleme sırasında ProgressPanel görünür.
    /// </summary>
    private async void btnSor_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSoru.Text))
        {
            XtraMessageBox.Show("Bir soru yazın (örn. Bu hafta en çok ne sattık?).", "Eksik bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSoru.Focus();
            return;
        }

        try
        {
            var asistan = new RaporAsistani(_context, Uygulama.AiServisi);
            string soru = txtSoru.Text;

            RaporAsistaniSonucu sonuc = await YapayZekaBekleme.CalistirAsync(this, btnSor,
                () => asistan.CevaplaAsync(soru, DateTime.Today), "Soru inceleniyor...");

            // Cevap beklenirken form kapatıldıysa yazılacak ekran kalmamıştır.
            if (IsDisposed)
                return;

            CevabiGoster(sonuc);
        }
        catch (Exception ex)
        {
            // Form kapanınca veritabanı bağlantısı da kapanır; yarıda kalan soru hata olarak gösterilmez.
            if (IsDisposed)
                return;

            XtraMessageBox.Show("Soru cevaplanamadı.\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void txtSoru_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && btnSor.Enabled)
        {
            e.SuppressKeyPress = true;
            btnSor_Click(sender, e);
        }
    }

    /// <summary>Cevap cümlesini, ayrıntı satırlarını ve cevabın nereden geldiğini yazar.</summary>
    private void CevabiGoster(RaporAsistaniSonucu sonuc)
    {
        lblCevap.Text = sonuc.Cevap;

        gridCevap.DataSource = sonuc.Satirlar;
        gridViewCevap.PopulateColumns();
        if (gridViewCevap.Columns["Baslik"] != null)
        {
            gridViewCevap.Columns["Baslik"].Caption = sonuc.Niyet != null ? TurAdi(sonuc.Niyet.Tur) : "Ayrıntı";
            gridViewCevap.Columns["Deger"].Caption = "Değer";
        }
        gridViewCevap.BestFitColumns();

        string neden = sonuc.YedekNedeni != null ? $" ({sonuc.YedekNedeni})" : string.Empty;
        if (sonuc.YedekMod)
            lblCevapKaynak.Text = "Yedek mod: bağlantı yoksa devreye giren basit mod, soruyu anahtar kelimelerle eşler; " +
                                  "cevap şablon cümledir." + neden;
        else if (!sonuc.Anlasildi)
            lblCevapKaynak.Text = "Yapay zeka (Gemini) soruyu geçerli bir rapora çeviremedi." + neden;
        else if (sonuc.SablonKullanildi)
            lblCevapKaynak.Text = "Soru yapay zeka (Gemini) ile anlaşıldı, sayılar rapor servisinden; cümle şablonla yazıldı." + neden;
        else
            lblCevapKaynak.Text = "Yapay zeka (Gemini) tarafından üretildi. Sayılar rapor servisinden hesaplandı.";
    }

    private static string TurAdi(RaporTuru tur) => tur switch
    {
        RaporTuru.EnCokSatan => "En çok satan",
        RaporTuru.GunlukCiro => "Ciro",
        RaporTuru.SaatlikYogunluk => "Saat",
        RaporTuru.PersonelSatisi => "Personel",
        RaporTuru.Fire => "Fire",
        RaporTuru.KritikStok => "Kritik stok",
        _ => "Ayrıntı"
    };

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }
}
