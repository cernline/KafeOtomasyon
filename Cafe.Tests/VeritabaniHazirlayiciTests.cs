using Cafe.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Tests;

public class VeritabaniHazirlayiciTests
{
    [Fact]
    public void Hazirla_Bos_Dosyada_Tablolari_Olusturur_Ve_Seed_Yukler()
    {
        // Gerçek migration'ları denemek için geçici bir dosya kullanılıyor.
        string dosya = Path.Combine(Path.GetTempPath(), $"kafe-test-{Guid.NewGuid()}.db");
        try
        {
            var secenekler = new DbContextOptionsBuilder<CafeDbContext>()
                .UseSqlite($"Data Source={dosya}")
                .Options;

            using (var context = new CafeDbContext(secenekler))
            {
                VeritabaniHazirlayici.Hazirla(context);
                // İkinci açılışta hata vermemeli ve veriyi çoğaltmamalı.
                VeritabaniHazirlayici.Hazirla(context);

                Assert.Equal(8, context.Masalar.Count());
                Assert.Equal(12, context.Malzemeler.Count());
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(dosya))
                File.Delete(dosya);
        }
    }
}
