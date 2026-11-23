using DevExpress.XtraEditors;

namespace Cafe.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);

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
}
