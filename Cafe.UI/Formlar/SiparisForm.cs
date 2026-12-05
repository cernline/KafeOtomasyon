using Cafe.Business;
using Cafe.Business.Odemeler;
using Cafe.Business.YapayZeka;
using Cafe.Data;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.Models.Exceptions;
using Cafe.UI.Raporlar;
using DevExpress.XtraEditors;

namespace Cafe.UI.Formlar;

/// <summary>
/// Bir masanın sipariş ekranı: soldan ürün seçilir, sağda kalemler, kupon,
/// hesap ve ödeme işlemleri yapılır. Bütün kurallar SiparisServisi'nde,
/// bu form yalnızca çağırıp sonucu gösterir.
/// </summary>
public partial class SiparisForm : XtraForm
{
    private readonly int _masaId;
    private readonly CafeDbContext _context;
    private readonly SiparisServisi _servis;

    // Masada henüz sipariş yoksa null. İlk ürün eklenince açılır,
    // böylece boş bir sipariş kaydı oluşmaz.
    private Siparis? _siparis;

    public SiparisForm(int masaId)
    {
        InitializeComponent();

        _masaId = masaId;
        _context = Uygulama.YeniContext();
        _servis = new SiparisServisi(_context, Uygulama.KafeAyarlari);
    }

    private void SiparisForm_Load(object sender, EventArgs e)
    {
        if (DesignMode)
            return;

        try
        {
            Masa masa = _context.Masalar.Find(_masaId)
                ?? throw new InvalidOperationException("Masa bulunamadı.");
            lblMasa.Text = $"Masa {masa.No}";
            Text = $"Sipariş - Masa {masa.No}";

            PersonelleriYukle();
            MusterileriYukle();
            UrunleriYukle();

            _siparis = _servis.AcikSiparisGetir(_masaId);
            EkraniGuncelle();
        }
        catch (Exception ex)
        {
            HataGoster("Sipariş ekranı açılamadı.", ex);
            Close();
        }
    }

    private void PersonelleriYukle()
    {
        lookUpPersonel.Properties.DataSource = _context.Personeller
            .Where(p => p.Aktif)
            .OrderBy(p => p.Ad)
            .Select(p => new { p.Id, p.Ad, p.Rol })
            .ToList();
        lookUpPersonel.Properties.DisplayMember = "Ad";
        lookUpPersonel.Properties.ValueMember = "Id";
        lookUpPersonel.Properties.PopulateColumns();
        lookUpPersonel.Properties.Columns["Id"].Visible = false;

        // Her seferinde seçmek zorunda kalınmasın diye ilk garson hazır seçili gelir.
        var personeller = _context.Personeller.Where(p => p.Aktif).OrderBy(p => p.Ad).ToList();
        if (personeller.Count > 0)
            lookUpPersonel.EditValue = personeller[0].Id;
    }

    /// <summary>Müşteri seçimi isteğe bağlıdır; boş bırakılırsa sipariş kayıtsız müşteriye açılır.</summary>
    private void MusterileriYukle()
    {
        lookUpMusteri.Properties.DataSource = _context.Musteriler
            .Where(m => m.Aktif)
            .OrderBy(m => m.Ad)
            .Select(m => new { m.Id, m.Ad, m.Telefon })
            .ToList();
        lookUpMusteri.Properties.DisplayMember = "Ad";
        lookUpMusteri.Properties.ValueMember = "Id";
        lookUpMusteri.Properties.PopulateColumns();
        lookUpMusteri.Properties.Columns["Id"].Visible = false;
    }

    private void lookUpMusteri_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
    {
        // Çarpı düğmesi seçimi temizler.
        if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)
            lookUpMusteri.EditValue = null;
    }

    private void UrunleriYukle()
    {
        // Grid'e entity yerine sade bir satır listesi veriliyor; kategori adı da görünsün.
        gridUrunler.DataSource = _context.Urunler
            .Where(u => u.Aktif)
            .OrderBy(u => u.Kategori!.Ad).ThenBy(u => u.Ad)
            .Select(u => new UrunSatiri
            {
                Id = u.Id,
                Ad = u.Ad,
                Kategori = u.Kategori!.Ad,
                Fiyat = u.Fiyat
            })
            .ToList();

        gridViewUrunler.PopulateColumns();
        gridViewUrunler.Columns["Id"].Visible = false;
        gridViewUrunler.Columns["Ad"].Caption = "Ürün";
        FiyatSutunu(gridViewUrunler.Columns["Fiyat"]);
    }

    /// <summary>Siparişe göre kalemleri, toplamları ve düğmeleri yeniler.</summary>
    private void EkraniGuncelle()
    {
        if (_siparis != null)
            _siparis = _servis.SiparisGetir(_siparis.Id);

        var kalemler = new List<KalemSatiri>();
        if (_siparis != null)
        {
            foreach (SiparisKalemi kalem in _siparis.Kalemler)
            {
                kalemler.Add(new KalemSatiri
                {
                    Id = kalem.Id,
                    Urun = kalem.Urun!.Ad,
                    Adet = kalem.Adet,
                    BirimFiyat = kalem.BirimFiyat,
                    Tutar = kalem.Tutar
                });
            }
        }

        gridKalemler.DataSource = kalemler;
        gridViewKalemler.PopulateColumns();
        gridViewKalemler.Columns["Id"].Visible = false;
        gridViewKalemler.Columns["Urun"].Caption = "Ürün";
        gridViewKalemler.Columns["BirimFiyat"].Caption = "Birim Fiyat";
        FiyatSutunu(gridViewKalemler.Columns["BirimFiyat"]);
        FiyatSutunu(gridViewKalemler.Columns["Tutar"]);

        ToplamlariYaz();
        DugmeleriAyarla();
    }

    private void ToplamlariYaz()
    {
        if (_siparis == null)
        {
            lblToplamlar.Text = "Henüz ürün eklenmedi.";
            lblToplam.Text = "Kalan: 0,00 ₺";
            lblBilgi.Text = "Yeni sipariş";
            calcTutar.Value = 0;
            return;
        }

        string kupon = _siparis.Kupon != null ? $" ({_siparis.Kupon.Kod})" : string.Empty;
        lblToplamlar.Text =
            $"Ara toplam: {_siparis.AraToplam:N2} ₺\n" +
            $"İndirim{kupon}: {(_siparis.Indirim > 0 ? "-" : "")}{_siparis.Indirim:N2} ₺\n" +
            $"KDV (dahil): {_siparis.Kdv:N2} ₺\n" +
            $"Toplam: {_siparis.Toplam:N2} ₺\n" +
            $"Ödenen: {_siparis.OdenenToplam:N2} ₺";
        lblToplam.Text = $"Kalan: {_siparis.KalanTutar:N2} ₺";

        string durum = _siparis.Durum switch
        {
            SiparisDurumu.HesapIstendi => "Hesap istendi",
            SiparisDurumu.Kapandi => "Kapandı",
            SiparisDurumu.Iptal => "İptal edildi",
            _ => "Açık"
        };
        lblBilgi.Text = $"Sipariş #{_siparis.Id} - {durum} - açılış {_siparis.Acilis:HH:mm}" +
            $" - tahmini hazırlık {_servis.TahminiHazirlikDk(_siparis)} dk";

        calcTutar.Value = _siparis.KalanTutar;
    }

    /// <summary>Siparişin durumuna göre hangi düğmenin çalışacağını belirler.</summary>
    private void DugmeleriAyarla()
    {
        bool siparisVar = _siparis != null;
        bool acik = _siparis == null || _siparis.Durum == SiparisDurumu.Acik;
        bool odemeVar = siparisVar && _siparis!.Odemeler.Count > 0;

        // Garson ve müşteri sipariş açılırken seçilir, sonra değişmez.
        lookUpPersonel.Enabled = !siparisVar;
        lookUpMusteri.Enabled = !siparisVar;
        if (siparisVar)
        {
            lookUpPersonel.EditValue = _siparis!.PersonelId;
            lookUpMusteri.EditValue = _siparis.MusteriId;
        }

        btnEkle.Enabled = acik;
        btnKalemCikar.Enabled = siparisVar && acik;
        btnKuponUygula.Enabled = siparisVar && !odemeVar;
        btnKuponKaldir.Enabled = siparisVar && !odemeVar && _siparis!.Kupon != null;
        btnOdemeAl.Enabled = siparisVar && _siparis!.Kalemler.Count > 0 && _siparis.KalanTutar > 0;
        btnIptal.Enabled = siparisVar && !odemeVar;
        btnAdisyon.Enabled = siparisVar && _siparis!.Kalemler.Count > 0;
        btnOneriEkle.Enabled = acik && gridViewOneriler.RowCount > 0;

        btnHesap.Enabled = siparisVar && !odemeVar && _siparis!.Kalemler.Count > 0;
        btnHesap.Text = siparisVar && _siparis!.Durum == SiparisDurumu.HesapIstendi
            ? "Hesabı Geri Al"
            : "Hesap İste";
    }

    private void UrunEkle()
    {
        if (gridViewUrunler.GetFocusedRow() is not UrunSatiri urun)
        {
            XtraMessageBox.Show("Önce listeden bir ürün seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int adet = Convert.ToInt32(spinAdet.Value);

        if (UrunuSipariseEkle(urun.Id, adet))
            spinAdet.Value = 1;
    }

    /// <summary>
    /// Ürünü siparişe ekler; masada sipariş yoksa önce açar. Menüden eklemede de
    /// menü asistanından eklemede de aynı yol kullanılır.
    /// </summary>
    private bool UrunuSipariseEkle(int urunId, int adet)
    {
        return Islem(() =>
        {
            if (_siparis == null)
            {
                if (lookUpPersonel.EditValue == null)
                    throw new ArgumentException("Siparişi açmak için garson seçin.");

                // Sipariş ilk ürünle birlikte açılır; ürün eklenemezse masada boş sipariş kalmaz.
                int? musteriId = lookUpMusteri.EditValue == null ? null : (int)lookUpMusteri.EditValue;
                _siparis = _servis.SiparisAcVeKalemEkle(_masaId, (int)lookUpPersonel.EditValue, musteriId, urunId, adet);
                return;
            }

            _servis.KalemEkle(_siparis.Id, urunId, adet);
        });
    }

    private void btnEkle_Click(object sender, EventArgs e)
    {
        UrunEkle();
    }

    private void gridViewUrunler_DoubleClick(object sender, EventArgs e)
    {
        UrunEkle();
    }

    private void btnKalemCikar_Click(object sender, EventArgs e)
    {
        if (gridViewKalemler.GetFocusedRow() is not KalemSatiri kalem)
        {
            XtraMessageBox.Show("Çıkarmak için bir kalem seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Islem(() => _servis.KalemCikar(_siparis!.Id, kalem.Id));
    }

    private void btnKuponUygula_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtKupon.Text))
        {
            XtraMessageBox.Show("Kupon kodunu yazın.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtKupon.Focus();
            return;
        }

        Islem(() =>
        {
            _servis.KuponUygula(_siparis!.Id, txtKupon.Text);
            txtKupon.Text = string.Empty;
        });
    }

    private void btnKuponKaldir_Click(object sender, EventArgs e)
    {
        Islem(() => _servis.KuponKaldir(_siparis!.Id));
    }

    private void btnHesap_Click(object sender, EventArgs e)
    {
        if (_siparis!.Durum == SiparisDurumu.HesapIstendi)
            Islem(() => _servis.HesabiGeriAl(_siparis.Id));
        else
            Islem(() => _servis.HesapIste(_siparis.Id));
    }

    private void btnOdemeAl_Click(object sender, EventArgs e)
    {
        // Seçilen yönteme göre nesne oluşturulur; servis hangisi olduğunu bilmeden çağırır.
        IOdemeYontemi yontem = (int)radioOdeme.EditValue == 1
            ? new KartOdeme()
            : new NakitOdeme();
        decimal verilen = calcTutar.Value;

        OdemeSonucu? sonuc = null;
        Islem(() => sonuc = _servis.OdemeAl(_siparis!.Id, yontem, verilen));

        if (sonuc == null)
            return;

        if (sonuc.ParaUstu > 0)
        {
            XtraMessageBox.Show($"Para üstü: {sonuc.ParaUstu:N2} ₺", "Ödeme",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        if (_siparis!.Durum == SiparisDurumu.Kapandi)
        {
            XtraMessageBox.Show("Hesap kapandı, masa boşaldı.", "Ödeme",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }

    /// <summary>Siparişin adisyon fişini önizleme penceresinde açar; oradan yazdırılır.</summary>
    private void btnAdisyon_Click(object sender, EventArgs e)
    {
        if (_siparis == null)
            return;

        try
        {
            // Önizleme penceresi kapanınca rapor nesnesi de bırakılır.
            using var rapor = new AdisyonRaporu(_siparis, GarsonAdi());
            RaporYardimcisi.Onizle(rapor, $"Adisyon - Masa {_siparis.Masa?.No}");
        }
        catch (Exception ex)
        {
            HataGoster("Adisyon hazırlanamadı.", ex);
        }
    }

    /// <summary>
    /// Siparişi açan garsonun adı. Garson sonradan pasif yapıldıysa seçim kutusunda
    /// görünmez, bu yüzden ad kutudan değil veritabanından okunur.
    /// </summary>
    private string GarsonAdi()
    {
        if (_siparis == null)
            return lookUpPersonel.Text;

        Personel? garson = _context.Personeller.Find(_siparis.PersonelId);
        return garson == null ? lookUpPersonel.Text : garson.Ad;
    }

    // ---------- Menü asistanı ----------

    /// <summary>
    /// İsteği menü asistanına gönderir. Beklerken panelde ProgressPanel görünür, düğme kapanır.
    /// Öneriler kod tarafından menüyle karşılaştırılmış olarak gelir.
    /// </summary>
    private async void btnOner_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtIstek.Text))
        {
            Uyar("Eksik bilgi", "Müşterinin ne istediğini yazın (örn. sütsüz, tatlı bir şey).");
            txtIstek.Focus();
            return;
        }

        try
        {
            var asistan = new MenuAsistani(_context, Uygulama.AiServisi);
            string istek = txtIstek.Text;
            Alerjen haric = SecilenAlerjenler();

            MenuAsistaniSonucu sonuc = await YapayZekaBekleme.CalistirAsync(groupAsistan, btnOner,
                () => asistan.OneriAlAsync(istek, haric), "Menüye bakılıyor...");

            // Cevap beklenirken form kapatıldıysa yazılacak ekran kalmamıştır.
            if (IsDisposed)
                return;

            OnerileriGoster(sonuc);
        }
        catch (Exception ex)
        {
            if (IsDisposed)
                return;

            HataGoster("Öneri alınamadı.", ex);
        }
    }

    private void txtIstek_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && btnOner.Enabled)
        {
            e.SuppressKeyPress = true;
            btnOner_Click(sender, e);
        }
    }

    private Alerjen SecilenAlerjenler()
    {
        Alerjen sonuc = Alerjen.Yok;
        if (chkSut.Checked)
            sonuc |= Alerjen.Sut;
        if (chkGluten.Checked)
            sonuc |= Alerjen.Gluten;
        if (chkKuruyemis.Checked)
            sonuc |= Alerjen.Kuruyemis;
        if (chkYumurta.Checked)
            sonuc |= Alerjen.Yumurta;
        return sonuc;
    }

    /// <summary>Önerileri listeler ve cevabın nereden geldiğini etiketle yazar.</summary>
    private void OnerileriGoster(MenuAsistaniSonucu sonuc)
    {
        // Alerjen yazısı yapay zekanın cümlesinden değil, ürünün veritabanındaki alanından.
        gridOneriler.DataSource = sonuc.Oneriler.Select(o => new OneriSatiri
        {
            UrunId = o.UrunId,
            Ad = o.Ad,
            Fiyat = o.Fiyat,
            Alerjenler = MenuAsistani.AlerjenYazisi(o.Alerjenler),
            Gerekce = o.Gerekce
        }).ToList();

        gridViewOneriler.PopulateColumns();
        gridViewOneriler.Columns["UrunId"].Visible = false;
        gridViewOneriler.Columns["Gerekce"].Visible = false;
        gridViewOneriler.Columns["Ad"].Caption = "Ürün";
        FiyatSutunu(gridViewOneriler.Columns["Fiyat"]);
        gridViewOneriler.BestFitColumns();

        string etiket;
        if (sonuc.Kaynak == null)
            etiket = "İşaretlenen alerjenlerden sonra menüde ürün kalmadı.";
        else if (sonuc.YedekMod)
            etiket = "Yedek mod: bağlantı yoksa devreye giren basit mod, istekteki kelimeleri menüde arar." +
                (sonuc.YedekNedeni != null ? $" ({sonuc.YedekNedeni})" : string.Empty);
        else
            etiket = "Öneriler yapay zeka (Gemini) tarafından üretildi, menüyle karşılaştırıldı.";

        if (sonuc.Oneriler.Count == 0 && sonuc.Kaynak != null)
            etiket = "Uygun ürün bulunamadı. " + etiket;

        lblKaynak.Text = etiket;
        DugmeleriAyarla();
    }

    private void btnOneriEkle_Click(object sender, EventArgs e)
    {
        OneriyiEkle();
    }

    private void gridViewOneriler_DoubleClick(object sender, EventArgs e)
    {
        if (btnOneriEkle.Enabled)
            OneriyiEkle();
    }

    private void OneriyiEkle()
    {
        if (gridViewOneriler.GetFocusedRow() is not OneriSatiri oneri)
        {
            Uyar("Uyarı", "Önce listeden bir öneri seçin.");
            return;
        }

        UrunuSipariseEkle(oneri.UrunId, 1);
    }

    private void btnIptal_Click(object sender, EventArgs e)
    {
        DialogResult cevap = XtraMessageBox.Show(
            "Sipariş iptal edilecek ve kullanılan malzemeler stoğa geri eklenecek. Emin misiniz?",
            "İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        bool basarili = Islem(() => _servis.IptalEt(_siparis!.Id));
        if (basarili)
            Close();
    }

    /// <summary>
    /// Bir sipariş işlemini çalıştırır, hata olursa anlamlı mesaj gösterir ve
    /// ekranı yeniler. Hata durumunda bağlamdaki yarım değişiklikler atılır.
    /// </summary>
    private bool Islem(Action islem)
    {
        try
        {
            islem();
            EkraniGuncelle();
            return true;
        }
        catch (YetersizStokException ex)
        {
            Uyar("Stok yetersiz", ex.Message);
        }
        catch (GecersizIndirimException ex)
        {
            Uyar("Kupon geçersiz", ex.Message);
        }
        catch (GecersizOdemeException ex)
        {
            Uyar("Ödeme alınamadı", ex.Message);
        }
        catch (SiparisKapaliException ex)
        {
            Uyar("İşlem yapılamaz", ex.Message);
        }
        catch (ArgumentException ex)
        {
            Uyar("Eksik bilgi", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Uyar("İşlem yapılamaz", ex.Message);
        }
        catch (Exception ex)
        {
            HataGoster("Beklenmeyen bir hata oluştu.", ex);
        }

        // Hata sonrası takipteki değişiklikleri bırakıp veritabanındaki hâli tekrar okuyoruz.
        _context.ChangeTracker.Clear();
        _siparis = _siparis == null ? null : _servis.AcikSiparisGetir(_masaId);
        EkraniGuncelle();
        return false;
    }

    private static void Uyar(string baslik, string mesaj)
    {
        XtraMessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void HataGoster(string mesaj, Exception ex)
    {
        XtraMessageBox.Show(mesaj + "\n\n" + ex.Message, "Hata",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private static void FiyatSutunu(DevExpress.XtraGrid.Columns.GridColumn sutun)
    {
        sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "N2";
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _context.Dispose();
        base.OnFormClosed(e);
    }

    /// <summary>Menü listesinde görünen satır.</summary>
    private class UrunSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
    }

    /// <summary>Menü asistanının öneri listesinde görünen satır.</summary>
    private class OneriSatiri
    {
        public int UrunId { get; set; }
        public string Ad { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public string Alerjenler { get; set; } = string.Empty;
        public string Gerekce { get; set; } = string.Empty;
    }

    /// <summary>Sipariş kalemleri listesinde görünen satır.</summary>
    private class KalemSatiri
    {
        public int Id { get; set; }
        public string Urun { get; set; } = string.Empty;
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal Tutar { get; set; }
    }
}
