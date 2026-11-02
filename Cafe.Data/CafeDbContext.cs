using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Data;

/// <summary>Uygulamanın veritabanı bağlamı: tabloları ve aralarındaki ilişkileri tanımlar.</summary>
public class CafeDbContext : DbContext
{
    public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options)
    {
    }

    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Malzeme> Malzemeler => Set<Malzeme>();
    public DbSet<UrunMalzeme> UrunMalzemeleri => Set<UrunMalzeme>();
    public DbSet<Masa> Masalar => Set<Masa>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Kupon> Kuponlar => Set<Kupon>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<StokHareketi> StokHareketleri => Set<StokHareketi>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Para ve miktar alanları decimal olarak saklanır.
        configurationBuilder.Properties<decimal>().HavePrecision(18, 3);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategori>(e =>
        {
            e.Property(k => k.Ad).HasMaxLength(100).IsRequired();
        });

        // Urun hiyerarşisi tek tabloda (TPH); UrunTipi sütunu hangi alt sınıf olduğunu belirtir.
        modelBuilder.Entity<Urun>(e =>
        {
            e.HasDiscriminator<UrunTipi>("UrunTipi")
                .HasValue<Icecek>(UrunTipi.Icecek)
                .HasValue<Yemek>(UrunTipi.Yemek)
                .HasValue<Tatli>(UrunTipi.Tatli);

            e.Property(u => u.Ad).HasMaxLength(100).IsRequired();
            e.Property(u => u.Aciklama).HasMaxLength(500);

            e.HasOne(u => u.Kategori)
                .WithMany()
                .HasForeignKey(u => u.KategoriId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Malzeme>(e =>
        {
            e.Property(m => m.Ad).HasMaxLength(100).IsRequired();
            e.Property(m => m.Birim).HasMaxLength(20).IsRequired();
        });

        // Reçete bağ tablosu: bileşik anahtar. Ürün silinince reçete satırları da silinir.
        modelBuilder.Entity<UrunMalzeme>(e =>
        {
            e.HasKey(x => new { x.UrunId, x.MalzemeId });

            e.HasOne(x => x.Urun)
                .WithMany(u => u.Receteler)
                .HasForeignKey(x => x.UrunId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Malzeme)
                .WithMany()
                .HasForeignKey(x => x.MalzemeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Masa>(e =>
        {
            e.HasIndex(m => m.No).IsUnique();
        });

        modelBuilder.Entity<Personel>(e =>
        {
            e.Property(p => p.Ad).HasMaxLength(100).IsRequired();
            e.Property(p => p.Rol).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<Musteri>(e =>
        {
            e.Property(m => m.Ad).HasMaxLength(100).IsRequired();
            e.Property(m => m.Telefon).HasMaxLength(20);
        });

        modelBuilder.Entity<Kupon>(e =>
        {
            e.Property(k => k.Kod).HasMaxLength(30).IsRequired();
            e.HasIndex(k => k.Kod).IsUnique();
        });

        // Sipariş hiçbir koşulda silinmez, bu yüzden bütün ilişkilerde silme engellenir (Restrict).
        modelBuilder.Entity<Siparis>(e =>
        {
            e.HasOne(s => s.Masa)
                .WithMany()
                .HasForeignKey(s => s.MasaId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(s => s.Personel)
                .WithMany()
                .HasForeignKey(s => s.PersonelId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(s => s.Musteri)
                .WithMany()
                .HasForeignKey(s => s.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(s => s.Kupon)
                .WithMany()
                .HasForeignKey(s => s.KuponId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SiparisKalemi>(e =>
        {
            e.HasOne(k => k.Siparis)
                .WithMany(s => s.Kalemler)
                .HasForeignKey(k => k.SiparisId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(k => k.Urun)
                .WithMany()
                .HasForeignKey(k => k.UrunId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Odeme>(e =>
        {
            e.HasOne(o => o.Siparis)
                .WithMany(s => s.Odemeler)
                .HasForeignKey(o => o.SiparisId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StokHareketi>(e =>
        {
            e.Property(h => h.Aciklama).HasMaxLength(500);

            e.HasOne(h => h.Malzeme)
                .WithMany()
                .HasForeignKey(h => h.MalzemeId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(h => h.Siparis)
                .WithMany()
                .HasForeignKey(h => h.SiparisId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
