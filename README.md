# Kafe Otomasyon ve Sipariş Yönetim Sistemi

Nesne Tabanlı Programlama dersi dönem projesi. Küçük bir kafenin masa, sipariş, stok ve rapor işlerini tek programda toplayan bir Windows masaüstü uygulaması. İki yerde yapay zeka (Gemini) kullanılıyor: sipariş ekranındaki menü asistanı ve rapor ekranındaki soru kutusu.

## Kullanılan teknolojiler

- C#, .NET 10, Windows Forms
- DevExpress WinForms 26.1 (Ribbon, grid, grafik, rapor bileşenleri)
- SQLite ve Entity Framework Core 10
- Gemini API
- xUnit (birim testleri)

## Proje yapısı

Çözüm beş projeden oluşuyor. Bağımlılık yönü: `Cafe.UI` → `Cafe.Business` → `Cafe.Data` → `Cafe.Models`.

| Proje | Görevi |
|---|---|
| `Cafe.Models` | Veri sınıfları, enum'lar ve özel hata sınıfları |
| `Cafe.Data` | Veritabanı bağlantısı, migration, örnek veri, `Repository<T>` |
| `Cafe.Business` | İş kuralları: sipariş, stok, indirim, ödeme, rapor ve yapay zeka servisleri, `CrudController<T>` |
| `Cafe.UI` | DevExpress formları ve yazdırılabilir raporlar |
| `Cafe.Tests` | Birim testleri |

Şemalar:

- Veritabanı tabloları ve ilişkileri: [docs/er-semasi.md](docs/er-semasi.md)
- Sınıf yapısı (kalıtım, arayüzler, generic sınıflar): [docs/sinif-semasi.md](docs/sinif-semasi.md)

## Kurulum ve çalıştırma

Gerekenler:

- Windows, Visual Studio 2026 (.NET masaüstü geliştirme iş yükü) ve .NET 10 SDK
- DevExpress WinForms 26.1. Paketler NuGet'ten kendiliğinden iner, ama bilgisayarda DevExpress lisansı ya da 30 günlük deneme lisansı kurulu olmalıdır. Lisans yoksa ya da deneme süresi bittiyse proje yine derlenir ve çalışır; derlemede lisans uyarısı çıkar, açılışta "About DevExpress" penceresi gelir ve rapor çıktılarına kırmızı bir deneme yazısı eklenir.

Çalıştırma: `KafeOtomasyon.sln` dosyasını açıp `Cafe.UI` projesini başlangıç projesi yapın ve çalıştırın. Komut satırından:

```
dotnet build
dotnet run --project Cafe.UI
```

### Veritabanı

Veritabanı dosyası repoda yoktur, kurmak için bir şey yapmak gerekmez. Uygulama ilk açıldığında kullanıcının `AppData\Local\KafeOtomasyon` klasöründe `kafe.db` dosyasını kendisi oluşturur ve örnek verileri (menü, masalar, personel, stok) yükler.

Deneme için ayrı bir veritabanı kullanmak isterseniz `KAFE_DB_YOLU` ortam değişkenine dosya yolunu yazın:

```
$env:KAFE_DB_YOLU = "C:\gecici\deneme.db"
dotnet run --project Cafe.UI
```

### Gemini anahtarı

Yapay zeka özellikleri için Gemini API anahtarı gerekir. Anahtar repoda tutulmaz, user-secrets ile eklenir:

```
cd Cafe.UI
dotnet user-secrets set "Gemini:ApiKey" "<anahtar>"
```

Anahtar eklenmezse program yine çalışır. Bu durumda, ya da Gemini'ye ulaşılamadığında, yedek mod devreye girer: menü asistanı istekteki kelimeleri menüde arar, rapor asistanı soruyu anahtar kelimelerle eşler. Ekranda cevabın yedek moddan geldiği ve nedeni yazar.

### Ayarlar

KDV oranı, happy hour saatleri ve oranı, Gemini model adı ve zaman aşımı `Cafe.UI/appsettings.json` dosyasından değiştirilebilir.

Beklenmeyen hatalar kullanıcıya mesajla gösterilir, ayrıntısı veritabanıyla aynı klasördeki `hatalar.log` dosyasına yazılır.

## Özellikler

Masa ve sipariş:

- Ana ekranda renkli masa planı (boş, dolu, hesap bekliyor)
- Siparişe ürün ekleme ve çıkarma, isteğe bağlı müşteri seçimi, tahmini hazırlık süresi
- Happy hour ve kupon indirimi; önce happy hour, kalan tutara kupon uygulanır
- Hesap isteme ve geri alma, sipariş iptali
- Nakit ya da kartla ödeme, parçalı ödeme, nakitte para üstü
- Adisyon fişi (80 mm) önizleme, yazdırma ve PDF

Stok:

- Ürün reçetesi: hangi malzemeden ne kadar kullanıldığı
- Ürün siparişe eklenince stok düşer, kalem çıkarılınca ya da sipariş iptal edilince geri eklenir
- Stok yetmiyorsa ürün siparişe eklenmez
- Stok girişi, fire (nedeniyle) ve sayım düzeltme; her işlem stok hareketi olarak kaydedilir
- Kritik seviyenin altına düşen malzemeler için ana ekranda uyarı

Tanım ekranları:

- Kategori, ürün (içecek, yemek, tatlı; alerjen bilgisi), malzeme, kupon, müşteri (geçmiş siparişleriyle), personel, masa
- Başka kayıtlarda kullanılan bir kayıt silinmez, pasif yapılır; kullanılmayan kayıt gerçekten silinir

Raporlar:

- Tarih aralığına göre ciro, kapanan ve iptal edilen sipariş sayısı
- Saatlik yoğunluk ve en çok satan ürünler grafikleri
- Gün sonu raporu (A4): ciro, ödeme yöntemi dağılımı, en çok satanlar, fire, kritik stok

Yapay zeka:

- Menü asistanı: müşterinin isteğine göre menüden en fazla üç ürün önerir, alerjen filtresi vardır, öneri tek tıkla siparişe eklenir
- Rapor asistanı: "Bu hafta en çok ne sattık?" gibi sorulara cevap verir
- Gemini anahtarı yokken ya da bağlantı kesildiğinde yedek mod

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

Menü asistanı, sipariş ekranının sağındaki paneldir. İstek ve aktif menü (ürün adı, kategori, alerjenler) Gemini'ye gönderilir; işaretlenen alerjenleri içeren ürünler hiç gönderilmez. Gelen öneriler menüyle karşılaştırılır, menüde olmayan ürün gösterilmez. Alerjen bilgisi veritabanından gösterilir. Görüntüdeki öneri Gemini'den alınmıştır.

| Rapor asistanı (rapor ekranında) |
|---|
| ![Rapor asistanı](docs/ekran-goruntuleri/26-rapor-asistani.png) |

Rapor asistanına "Bu hafta en çok ne sattık?", "Dün cirom ne kadardı?" gibi sorular yazılır. Gemini soruyu yalnızca rapor türü, gün sayısı (bugün dahil) ve satır sınırından oluşan bir JSON'a çevirir. Program bu değerleri denetler (tür listede olmalı, gün 1-90, sınır 1-20); uymazsa "Bu soruyu anlayamadım" der. Yapay zekanın yazdığı hiçbir metin sorguya dönüşmez, sayıları `RaporServisi` hesaplar. Sonuç Gemini'ye geri gönderilip kısa bir cümleye çevrilir; cümlede hesapta olmayan bir sayı varsa ya da Gemini'ye ulaşılamazsa programın kendi şablon cümlesi gösterilir.

| Adisyon fişi (sipariş ekranından) | Gün sonu raporu (rapor ekranından) |
|---|---|
| ![Adisyon önizleme](docs/ekran-goruntuleri/27-adisyon-onizleme.png) | ![Gün sonu önizleme](docs/ekran-goruntuleri/28-gun-sonu-onizleme.png) |

Adisyon fişi 80 mm rulo kâğıda, gün sonu raporu A4'e göre hazırlanır. Önizleme penceresinden yazdırılabilir ya da PDF olarak kaydedilebilir. Örnek veriyle alınmış PDF'ler: [adisyon-ornek.pdf](docs/ornek-raporlar/adisyon-ornek.pdf), [gun-sonu-ornek.pdf](docs/ornek-raporlar/gun-sonu-ornek.pdf). Raporlardaki kırmızı İngilizce not, DevExpress deneme sürümünün eklediği yazıdır.

Diğer ekranlar (kategori, kupon, müşteri ve geçmiş siparişleri, personel, masa, doğrulama, silme engeli, geçersiz kupon, yetersiz stok, ödeme, kritik stok uyarısı) [docs/ekran-goruntuleri](docs/ekran-goruntuleri) klasöründe.

## Testler

`Cafe.Tests` projesinde 247 birim testi var. Testler arayüze ve internete ihtiyaç duymaz: veritabanı olarak bellekte açılan SQLite, Gemini yerine sahte HTTP cevapları kullanılır. Bu yüzden DevExpress ya da Gemini anahtarı olmadan da çalışır.

```
dotnet test
```

Test edilen başlıca konular: sipariş ve ödeme kuralları, stok düşme ve geri alma, indirim sırası, silme ve pasifleştirme kuralı, rapor hesapları (iptal edilen sipariş ciroya girmez), yapay zeka cevaplarının doğrulanması ve yedek moda geçiş.

## Durum

- [x] Veri sınıfları ve veritabanı şeması (12 tablo)
- [x] Başlangıç verisi
- [x] Ortak veri erişimi (`Repository<T>`) ve silme / pasifleştirme kuralı (`CrudController<T>`)
- [x] Sipariş, stok, indirim ve ödeme servisleri
- [x] DevExpress arayüzü: ana ekran ve masa planı, sipariş ekranı, tanım ekranları (kategori, ürün ve reçete, malzeme ve stok, kupon, müşteri, personel, masa), kritik stok uyarısı
- [x] Rapor ekranı: tarih aralığına göre ciro, kapanan ve iptal edilen sipariş sayısı, saatlik yoğunluk ve en çok satan ürünler grafikleri
- [x] Yazdırılabilir raporlar (adisyon fişi, gün sonu)
- [x] Yapay zeka: menü asistanı (sipariş ekranında öneri, alerjen filtresi, siparişe ekleme)
- [x] Yapay zeka: doğal dille rapor (rapor ekranında soru kutusu, niyet doğrulama, şablon cümleye düşme)
- [x] Birim testleri
- [x] ER şeması ve sınıf şeması
