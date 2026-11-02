using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cafe.Data;

/// <summary>
/// Yalnızca geliştirme sırasında (migration komutları için) kullanılır;
/// uygulama çalışırken DbContext normal yoldan oluşturulur.
/// </summary>
public class CafeDbContextFactory : IDesignTimeDbContextFactory<CafeDbContext>
{
    public CafeDbContext CreateDbContext(string[] args)
    {
        var secenekler = new DbContextOptionsBuilder<CafeDbContext>()
            .UseSqlite(VeritabaniYolu.BaglantiDizesi())
            .Options;

        return new CafeDbContext(secenekler);
    }
}
