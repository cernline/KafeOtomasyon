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

Veritabanı dosyası repoda yoktur. Uygulama ilk açıldığında kullanıcının `AppData\Local\KafeOtomasyon` klasöründe kendiliğinden oluşturulur ve örnek veriler (menü, masalar, stok) yüklenir. Deneme için ayrı bir veritabanı kullanılacaksa `KAFE_DB_YOLU` ortam değişkenine dosya yolu yazılabilir.

Beklenmeyen hatalar kullanıcıya mesajla gösterilir, ayrıntısı aynı klasördeki `hatalar.log` dosyasına yazılır.

## Ekran görüntüleri

| Masa planı | Sipariş ekranı |
|---|---|
| ![Masa planı](docs/ekran-goruntuleri/01-ana-ekran-masa-plani.png) | ![Kuponlu sipariş](docs/ekran-goruntuleri/07-siparis-kupon-indirimi.png) |

| Ürün ve reçete | Malzeme ve stok |
|---|---|
| ![Ürün ve reçete](docs/ekran-goruntuleri/20-urun-recete.png) | ![Kritik stok](docs/ekran-goruntuleri/21-malzeme-stok-kritik.png) |

| Raporlar |
|---|
| ![Rapor ekranı](docs/ekran-goruntuleri/24-rapor-ekrani.png) |

Diğer ekranlar (kategori, kupon, müşteri ve geçmiş siparişleri, personel, masa, doğrulama, silme engeli, geçersiz kupon, yetersiz stok, ödeme, kritik stok uyarısı) `docs/ekran-goruntuleri` klasöründe.

## Durum

Geliştirme aşamasında.

- [x] Veri sınıfları ve veritabanı şeması (12 tablo)
- [x] Başlangıç verisi
- [x] Ortak veri erişimi (`Repository<T>`) ve silme / pasifleştirme kuralı (`CrudController<T>`)
- [x] Sipariş, stok, indirim ve ödeme servisleri
- [x] DevExpress arayüzü: ana ekran ve masa planı, sipariş ekranı, tanım ekranları (kategori, ürün ve reçete, malzeme ve stok, kupon, müşteri, personel, masa), kritik stok uyarısı
- [x] Rapor ekranı: tarih aralığına göre ciro, kapanan ve iptal edilen sipariş sayısı, saatlik yoğunluk ve en çok satan ürünler grafikleri
- [ ] Yazdırılabilir raporlar (adisyon fişi, gün sonu)
- [ ] Yapay zeka özellikleri
