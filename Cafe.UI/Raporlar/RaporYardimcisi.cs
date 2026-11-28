using System.IO;
using DevExpress.XtraReports.UI;

namespace Cafe.UI.Raporlar;

/// <summary>Raporları önizlemek ve PDF olarak kaydetmek için kısa yardımcılar.</summary>
public static class RaporYardimcisi
{
    /// <summary>
    /// Raporu önizleme penceresinde açar. Pencerede yazdırma ve PDF'e
    /// aktarma düğmeleri hazır gelir.
    /// </summary>
    public static void Onizle(XtraReport rapor, string baslik)
    {
        using var arac = new ReportPrintTool(rapor);
        arac.PreviewRibbonForm.Text = baslik;
        arac.ShowRibbonPreviewDialog();
    }

    /// <summary>Raporu verilen yola PDF olarak kaydeder. Klasör yoksa oluşturulur.</summary>
    public static void PdfKaydet(XtraReport rapor, string yol)
    {
        string? klasor = Path.GetDirectoryName(yol);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        rapor.ExportToPdf(yol);
    }
}
