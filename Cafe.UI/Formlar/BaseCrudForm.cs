using Cafe.Business;
using Cafe.Models.Exceptions;
using DevExpress.XtraEditors;

namespace Cafe.UI.Formlar;

/// <summary>
/// Basit tanım ekranlarının (kategori, kupon, müşteri, personel) ortak taban formu.
/// Düğmeler, liste ve hata mesajları burada; tabloya özel işler alt formlarda.
///
/// Not: WinForms tasarımcısı generic ya da abstract taban formları açamıyor.
/// Bu yüzden form generic değil ve metotlar abstract yerine virtual yazıldı.
/// Generic kısım (CrudController&lt;T&gt;) alt formların içinde kullanılıyor.
/// </summary>
public partial class BaseCrudForm : XtraForm
{
    // "Yeni"ye basılıp alanlar boşaltıldıysa true; o sırada listede seçili kayıt yok sayılır.
    private bool _yeniKayit;

    public BaseCrudForm()
    {
        InitializeComponent();
        gridViewKayitlar.RowClick += gridViewKayitlar_RowClick;
    }

    // ---- Alt formların dolduracağı metotlar ----

    /// <summary>Listeyi veritabanından yeniden okur.</summary>
    protected virtual void VerileriYukle()
    {
        throw new NotImplementedException("Alt form VerileriYukle metodunu yazmalı.");
    }

    /// <summary>Listede seçilen kaydı düzenleme alanlarına doldurur (null ise alanları temizler).</summary>
    protected virtual void KaydiGoster(object? kayit)
    {
        throw new NotImplementedException("Alt form KaydiGoster metodunu yazmalı.");
    }

    /// <summary>Düzenleme alanlarındaki bilgiyi kaydeder (yeni ya da güncelleme).</summary>
    protected virtual void KaydiKaydet()
    {
        throw new NotImplementedException("Alt form KaydiKaydet metodunu yazmalı.");
    }

    /// <summary>Seçili kaydı siler ya da pasifleştirir.</summary>
    protected virtual SilmeSonucu SeciliKaydiSil()
    {
        throw new NotImplementedException("Alt form SeciliKaydiSil metodunu yazmalı.");
    }

    /// <summary>Listede seçili satırdaki nesne.</summary>
    protected object? SeciliKayit => _yeniKayit ? null : gridViewKayitlar.GetFocusedRow();

    // ---- Ortak akış ----

    private void BaseCrudForm_Load(object sender, EventArgs e)
    {
        // Tasarımcıda açılırken veritabanına gidilmesin.
        if (DesignMode)
            return;

        ListeyiYenile();
    }

    private void ListeyiYenile()
    {
        try
        {
            VerileriYukle();
            _yeniKayit = false;
            KaydiGoster(SeciliKayit);
        }
        catch (Exception ex)
        {
            HataGoster("Kayıtlar yüklenemedi.", ex);
        }
    }

    private void gridViewKayitlar_FocusedRowChanged(object sender,
        DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        if (DesignMode)
            return;

        _yeniKayit = false;
        KaydiGoster(SeciliKayit);
    }

    /// <summary>"Yeni"den sonra aynı satıra tıklanırsa odak değişmez; kayıt yine de alanlara gelsin.</summary>
    private void gridViewKayitlar_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
    {
        if (!_yeniKayit)
            return;

        _yeniKayit = false;
        KaydiGoster(SeciliKayit);
    }

    private void btnYeni_Click(object sender, EventArgs e)
    {
        // Listede odak eski satırda kalır; alanlar boşken "Sil" o satırı silmesin diye işaretlenir.
        _yeniKayit = true;
        gridViewKayitlar.ClearSelection();
        KaydiGoster(null);
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        // Önce ekrandaki kurallar (boş alan vb.) kontrol edilir.
        if (!dxValidationProvider.Validate())
            return;

        try
        {
            KaydiKaydet();
            ListeyiYenile();
            XtraMessageBox.Show("Kayıt kaydedildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            // Sınıflardaki doğrulamalardan gelen hatalar (örn. boş ad, geçersiz oran).
            // .NET mesajın sonuna "(Parameter 'value')" ekliyor; kullanıcıya gösterilmemeli.
            string mesaj = ex.ParamName == null
                ? ex.Message
                : ex.Message.Replace($" (Parameter '{ex.ParamName}')", string.Empty);
            XtraMessageBox.Show(mesaj, "Geçersiz Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            HataGoster("Kayıt kaydedilemedi.", ex);
        }
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (SeciliKayit == null)
        {
            XtraMessageBox.Show("Önce listeden bir kayıt seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult cevap = XtraMessageBox.Show("Seçili kayıt silinsin mi?", "Silme Onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            SilmeSonucu sonuc = SeciliKaydiSil();
            ListeyiYenile();

            string mesaj = sonuc == SilmeSonucu.Silindi
                ? "Kayıt silindi."
                : "Kayıt geçmiş işlemlerde kullanıldığı için silinmedi, pasif yapıldı.";
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SilmeEngellendiException ex)
        {
            XtraMessageBox.Show(ex.Message, "Silinemez",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            HataGoster("Kayıt silinemedi.", ex);
        }
    }

    private void btnYenile_Click(object sender, EventArgs e)
    {
        ListeyiYenile();
    }

    protected static void HataGoster(string baslik, Exception ex)
    {
        XtraMessageBox.Show(baslik + "\n\n" + ex.Message, "Hata",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
