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
| `Cafe.UI` | DevExpress arayüzü (formlar ve ekranlar) |
| `Cafe.Models` | Veri sınıfları, enum'lar ve özel hata sınıfları |
| `Cafe.Data` | Veritabanı bağlantısı ve veri erişimi |
| `Cafe.Business` | İş kuralları ve servisler |
| `Cafe.Tests` | Birim testleri |

Veritabanı tabloları ve ilişkileri için: [docs/er-semasi.md](docs/er-semasi.md)

## Kurulum ve çalıştırma

Gerekenler:

- Visual Studio 2026 (.NET masaüstü geliştirme iş yükü) ve .NET 10 SDK
- DevExpress WinForms 26.1. Paketler NuGet'ten kendiliğinden iner; derleme uyarısı vermemesi için bilgisayarda DevExpress lisansı ya da 30 günlük deneme lisansı kurulu olmalıdır.

Çalıştırma: `KafeOtomasyon.sln` dosyasını açıp `Cafe.UI` projesini başlangıç projesi yapın ve çalıştırın. Komut satırından:

```
dotnet build
dotnet test
dotnet run --project Cafe.UI
```

Yapay zeka özellikleri için Gemini API anahtarı gerekir. Anahtar repoda tutulmaz, user-secrets ile eklenir:

```
cd Cafe.UI
dotnet user-secrets set "Gemini:ApiKey" "<anahtar>"
```

KDV oranı ve happy hour saatleri `Cafe.UI/appsettings.json` dosyasından değiştirilebilir.

Veritabanı dosyası repoda yoktur. Uygulama ilk açıldığında kullanıcının `AppData\Local\KafeOtomasyon` klasöründe kendiliğinden oluşturulur ve örnek veriler (menü, masalar, stok) yüklenir.

## Durum

Geliştirme aşamasında.

- [x] Veri sınıfları ve veritabanı şeması (12 tablo)
- [x] Başlangıç verisi
- [x] Ortak veri erişimi (`Repository<T>`) ve silme / pasifleştirme kuralı (`CrudController<T>`)
- [x] Sipariş, stok, indirim ve ödeme servisleri
- [ ] DevExpress arayüzü (başladı: ana ekran, masa planı, kategori ekranı)
- [ ] Raporlar
- [ ] Yapay zeka özellikleri
