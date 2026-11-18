using Cafe.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Tests;

/// <summary>
/// Testler için bellekte çalışan geçici SQLite veritabanı. Her test kendi
/// boş veritabanını alır, test bitince bağlantı kapanır ve veri silinir.
/// </summary>
public class TestVeritabani : IDisposable
{
    private readonly SqliteConnection _baglanti;

    public CafeDbContext Context { get; }

    public TestVeritabani(bool seedYukle = false)
    {
        // Bellekteki veritabanı, bağlantı açık kaldığı sürece yaşar.
        _baglanti = new SqliteConnection("DataSource=:memory:");
        _baglanti.Open();

        var secenekler = new DbContextOptionsBuilder<CafeDbContext>()
            .UseSqlite(_baglanti)
            .Options;

        Context = new CafeDbContext(secenekler);
        Context.Database.EnsureCreated();

        if (seedYukle)
            SeedData.Yukle(Context);
    }

    public void Dispose()
    {
        Context.Dispose();
        _baglanti.Dispose();
    }
}
