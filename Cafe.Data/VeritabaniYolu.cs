namespace Cafe.Data;

/// <summary>
/// SQLite veritabanı dosyasının yolunu üretir. Dosya, kullanıcının
/// uygulama verileri klasöründe tutulur; repoda sabit bir yol yoktur.
/// </summary>
public static class VeritabaniYolu
{
    public static string DosyaYolu()
    {
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "KafeOtomasyon");

        Directory.CreateDirectory(klasor);
        return Path.Combine(klasor, "kafe.db");
    }

    public static string BaglantiDizesi() => $"Data Source={DosyaYolu()}";
}
