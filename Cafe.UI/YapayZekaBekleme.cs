using DevExpress.XtraWaitForm;

namespace Cafe.UI;

/// <summary>
/// Yapay zeka çağrısı beklenirken ekranın ortasında DevExpress ProgressPanel gösterir.
/// Çağrı async/await ile yapıldığı için arayüz donmaz; bu sürede düğme kapalı kalır.
/// </summary>
/// <example>
/// <code>
/// var sonuc = await YapayZekaBekleme.CalistirAsync(this, btnOner,
///     () => Uygulama.AiServisi.MenuOnerisiAlAsync(txtIstek.Text, menu));
/// lblKaynak.Text = sonuc.Etiket;
/// </code>
/// </example>
public static class YapayZekaBekleme
{
    /// <summary>
    /// Paneli gösterir, işlemi bekler, iş bitince (hata olsa da) paneli kaldırıp düğmeyi açar.
    /// </summary>
    /// <param name="kapsayici">Panelin ortasında görüneceği form ya da panel.</param>
    /// <param name="dugme">Bekleme sırasında kapatılacak düğme; yoksa null.</param>
    public static async Task<T> CalistirAsync<T>(Control kapsayici, Control? dugme, Func<Task<T>> islem,
        string aciklama = "Cevap bekleniyor...")
    {
        var panel = new ProgressPanel
        {
            Caption = "Yapay zeka",
            Description = aciklama,
            Size = new Size(260, 66),
            ShowCaption = true,
            ShowDescription = true
        };
        panel.Location = new Point(
            Math.Max(0, (kapsayici.ClientSize.Width - panel.Width) / 2),
            Math.Max(0, (kapsayici.ClientSize.Height - panel.Height) / 2));

        kapsayici.Controls.Add(panel);
        panel.BringToFront();
        if (dugme != null)
            dugme.Enabled = false;

        try
        {
            return await islem();
        }
        finally
        {
            kapsayici.Controls.Remove(panel);
            panel.Dispose();
            if (dugme != null)
                dugme.Enabled = true;
        }
    }
}
