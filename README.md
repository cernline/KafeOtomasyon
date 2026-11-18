# Kafe Otomasyon ve Sipariş Yönetim Sistemi

Nesne Tabanlı Programlama dersi dönem projesi. Küçük bir kafenin sipariş, stok ve raporlama ihtiyacını yapay zeka desteğiyle çözen bir masaüstü uygulaması.

## Kullanılan teknolojiler

- C# ve .NET (Windows Forms)
- DevExpress WinForms bileşenleri
- SQLite + Entity Framework Core
- Gemini API (yapay zeka özellikleri)
- xUnit (birim testler)

## Proje yapısı

| Proje | Görevi |
|---|---|
| `Cafe.Models` | Veri sınıfları, enum'lar ve özel hata sınıfları |
| `Cafe.Data` | Veritabanı bağlantısı ve veri erişimi |
| `Cafe.Business` | İş kuralları ve servisler |
| `Cafe.Tests` | Birim testleri |

Veritabanı tabloları ve ilişkileri için: [docs/er-semasi.md](docs/er-semasi.md)

## Kurulum ve çalıştırma

Gerekenler: .NET 10 SDK.

```
dotnet build
dotnet test
```

Veritabanı dosyası repoda yoktur. Uygulama ilk açıldığında kullanıcının `AppData\Local\KafeOtomasyon` klasöründe kendiliğinden oluşturulur ve örnek veriler (menü, masalar, stok) yüklenir.

Arayüz eklendiğinde bu bölüme çalıştırma adımları da yazılacak.

## Durum

Geliştirme aşamasında.

- [x] Veri sınıfları ve veritabanı şeması (12 tablo)
- [x] Başlangıç verisi
- [x] Ortak veri erişimi (`Repository<T>`) ve silme / pasifleştirme kuralı (`CrudController<T>`)
- [ ] Sipariş, stok, indirim ve ödeme servisleri
- [ ] DevExpress arayüzü
- [ ] Raporlar
- [ ] Yapay zeka özellikleri
