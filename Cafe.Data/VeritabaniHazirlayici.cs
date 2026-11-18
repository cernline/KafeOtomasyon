using Microsoft.EntityFrameworkCore;

namespace Cafe.Data;

/// <summary>
/// Uygulama açılırken çağrılır: veritabanı yoksa oluşturur, bekleyen
/// migration'ları uygular ve başlangıç verisini yükler.
/// </summary>
public static class VeritabaniHazirlayici
{
    public static void Hazirla(CafeDbContext context)
    {
        context.Database.Migrate();
        SeedData.Yukle(context);
    }

    /// <summary>Uygulamanın kullanacağı DbContext'i oluşturur.</summary>
    public static CafeDbContext ContextOlustur()
    {
        var secenekler = new DbContextOptionsBuilder<CafeDbContext>()
            .UseSqlite(VeritabaniYolu.BaglantiDizesi())
            .Options;

        return new CafeDbContext(secenekler);
    }
}
