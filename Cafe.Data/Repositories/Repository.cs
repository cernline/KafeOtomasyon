using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Data.Repositories;

/// <summary>
/// Bütün tablolar için ortak veri erişim sınıfı. Her tablo için
/// ayrı sınıf yazmamak adına generic yapıldı.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    private readonly CafeDbContext _context;
    private readonly DbSet<T> _tablo;

    public Repository(CafeDbContext context)
    {
        _context = context;
        _tablo = context.Set<T>();
    }

    public List<T> HepsiniGetir() => _tablo.ToList();

    public T? IdIleGetir(int id) => _tablo.Find(id);

    public List<T> Bul(Expression<Func<T, bool>> kosul) => _tablo.Where(kosul).ToList();

    public void Ekle(T kayit) => _tablo.Add(kayit);

    public void Guncelle(T kayit) => _tablo.Update(kayit);

    public void Sil(T kayit) => _tablo.Remove(kayit);

    public void Kaydet() => _context.SaveChanges();
}
