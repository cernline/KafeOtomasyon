using System.Linq.Expressions;

namespace Cafe.Data.Repositories;

/// <summary>Bir tablo üzerindeki temel veri erişim işlemleri.</summary>
public interface IRepository<T> where T : class
{
    List<T> HepsiniGetir();

    T? IdIleGetir(int id);

    /// <summary>Verilen koşula uyan kayıtları getirir.</summary>
    List<T> Bul(Expression<Func<T, bool>> kosul);

    void Ekle(T kayit);

    void Guncelle(T kayit);

    void Sil(T kayit);

    /// <summary>Yapılan değişiklikleri veritabanına yazar.</summary>
    void Kaydet();
}
