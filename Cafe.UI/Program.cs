using System.IO;
using Cafe.Data;
using DevExpress.XtraEditors;

namespace Cafe.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);

        // Hiçbir yerde yakalanmayan hatalar kullanıcıya anlaşılır bir mesajla gösterilir,
        // ayrıntısı da sonradan incelenebilsin diye dosyaya yazılır.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (sender, e) => BeklenmeyenHata(e.Exception);

        try
        {
            Uygulama.Baslat();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                "Uygulama başlatılamadı. Veritabanı ya da ayar dosyası okunamadı.\n\n" + ex.Message,
                "Başlatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }

    private static void BeklenmeyenHata(Exception ex)
    {
        try
        {
            string dosya = Path.Combine(Path.GetDirectoryName(VeritabaniYolu.DosyaYolu())!, "hatalar.log");
            File.AppendAllText(dosya, $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // Kayıt dosyasına yazılamazsa mesaj yine gösterilsin.
        }

        XtraMessageBox.Show("Beklenmeyen bir hata oluştu, işlem tamamlanamadı.\n\n" + ex.Message,
            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
