namespace Cafe.Data;

/// <summary>
/// SQLite veritabanı dosyasının yolunu üretir. Dosya, kullanıcının
/// uygulama verileri klasöründe tutulur; repoda sabit bir yol yoktur.
/// </summary>
public static class VeritabaniYolu
{
    public static string DosyaYolu()
    {
        // Deneme ya da sunum için ayrı bir veritabanı kullanılmak istenirse
        // KAFE_DB_YOLU ortam değişkenine dosya yolu yazılır.
        string? ozelYol = Environment.GetEnvironmentVariable("KAFE_DB_YOLU");
        if (!string.IsNullOrWhiteSpace(ozelYol))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ozelYol))!);
            return ozelYol;
        }

        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "KafeOtomasyon");

        Directory.CreateDirectory(klasor);
        return Path.Combine(klasor, "kafe.db");
    }

    public static string BaglantiDizesi() => $"Data Source={DosyaYolu()}";
}
