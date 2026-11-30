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

| Menü asistanı (sipariş ekranında) |
|---|
| ![Menü asistanı](docs/ekran-goruntuleri/25-menu-asistani.png) |

Menü asistanı, sipariş ekranının sağındaki paneldir. İstek ve aktif menü (ürün adı, kategori, alerjenler) Gemini'ye gönderilir; işaretlenen alerjenleri içeren ürünler hiç gönderilmez. Gelen öneriler menüyle karşılaştırılır, menüde olmayan ürün gösterilmez. Alerjen bilgisi veritabanından gösterilir. Anahtar yoksa ya da Gemini'ye ulaşılamazsa yedek mod devreye girer; bu, istekteki kelimeleri menüde arayan basit bir moddur ve ekranda "Yedek mod" yazar. Görüntüdeki öneri Gemini'den alınmıştır.

| Rapor asistanı (rapor ekranında) |
|---|
| ![Rapor asistanı](docs/ekran-goruntuleri/26-rapor-asistani.png) |

Rapor asistanına "Bu hafta en çok ne sattık?", "Dün cirom ne kadardı?" gibi sorular yazılır. Gemini soruyu yalnızca rapor türü, gün sayısı (bugün dahil) ve satır sınırından oluşan bir JSON'a çevirir. Program bu değerleri denetler (tür listede olmalı, gün 1-90, sınır 1-20); uymazsa "Bu soruyu anlayamadım" der. Yapay zekanın yazdığı hiçbir metin sorguya dönüşmez, sayıları `RaporServisi` hesaplar. Sonuç Gemini'ye geri gönderilip kısa bir cümleye çevrilir; cümlede hesapta olmayan bir sayı varsa ya da Gemini'ye ulaşılamazsa programın kendi şablon cümlesi gösterilir. Yedek modda soru anahtar kelimelerle eşlenir.

| Adisyon fişi (sipariş ekranından) | Gün sonu raporu (rapor ekranından) |
|---|---|
| ![Adisyon önizleme](docs/ekran-goruntuleri/27-adisyon-onizleme.png) | ![Gün sonu önizleme](docs/ekran-goruntuleri/28-gun-sonu-onizleme.png) |

Adisyon fişi 80 mm rulo kâğıda, gün sonu raporu A4'e göre hazırlanır. Önizleme penceresinden yazdırılabilir ya da PDF olarak kaydedilebilir. Örnek veriyle alınmış PDF'ler: [adisyon-ornek.pdf](docs/ornek-raporlar/adisyon-ornek.pdf), [gun-sonu-ornek.pdf](docs/ornek-raporlar/gun-sonu-ornek.pdf). Raporlardaki kırmızı İngilizce not, DevExpress deneme sürümünün eklediği yazıdır.

Diğer ekranlar (kategori, kupon, müşteri ve geçmiş siparişleri, personel, masa, doğrulama, silme engeli, geçersiz kupon, yetersiz stok, ödeme, kritik stok uyarısı) `docs/ekran-goruntuleri` klasöründe.

## Durum

Geliştirme aşamasında.

- [x] Veri sınıfları ve veritabanı şeması (12 tablo)
- [x] Başlangıç verisi
- [x] Ortak veri erişimi (`Repository<T>`) ve silme / pasifleştirme kuralı (`CrudController<T>`)
- [x] Sipariş, stok, indirim ve ödeme servisleri
- [x] DevExpress arayüzü: ana ekran ve masa planı, sipariş ekranı, tanım ekranları (kategori, ürün ve reçete, malzeme ve stok, kupon, müşteri, personel, masa), kritik stok uyarısı
- [x] Rapor ekranı: tarih aralığına göre ciro, kapanan ve iptal edilen sipariş sayısı, saatlik yoğunluk ve en çok satan ürünler grafikleri
- [x] Yazdırılabilir raporlar (adisyon fişi, gün sonu)
- [x] Yapay zeka: menü asistanı (sipariş ekranında öneri, alerjen filtresi, siparişe ekleme)
- [x] Yapay zeka: doğal dille rapor (rapor ekranında soru kutusu, niyet doğrulama, şablon cümleye düşme)
