# Sınıf Şeması

Projedeki sınıfların hepsi burada yok. Kalıtım, arayüz ve generic kullanılan yerler altı parçada gösterildi. Veri sınıflarının alanları için [er-semasi.md](er-semasi.md) dosyasına bakılabilir.

## 1. Ürün hiyerarşisi

`Urun` soyut sınıftır, kendisinden nesne oluşturulmaz. Menüdeki her ürün `Icecek`, `Yemek` ya da `Tatli` nesnesidir. Veritabanında üçü de tek tabloda durur, hangisi olduğu `UrunTipi` sütunundan anlaşılır.

```mermaid
classDiagram
    class IPasiflestirilebilir {
        <<interface>>
        +int Id
        +bool Aktif
    }
    class Urun {
        <<abstract>>
        +string Ad
        +decimal Fiyat
        +int HazirlamaSuresi
        +Alerjen Alerjenler
        +List~UrunMalzeme~ Receteler
        +UrunTipi Tip
        +DetayMetni()* string
        +TahminiHazirlikDk(int adet) int
    }
    class Icecek {
        +IcecekBoyu Boy
        +bool SicakMi
        +DetayMetni() string
        +TahminiHazirlikDk(int adet) int
    }
    class Yemek {
        +DetayMetni() string
    }
    class Tatli {
        +DetayMetni() string
        +TahminiHazirlikDk(int adet) int
    }
    class Alerjen {
        <<enumeration>>
        Yok
        Sut
        Gluten
        Kuruyemis
        Yumurta
    }
    IPasiflestirilebilir <|.. Urun
    Urun <|-- Icecek
    Urun <|-- Yemek
    Urun <|-- Tatli
    Urun --> Alerjen
```

`TahminiHazirlikDk` her türde farklı hesaplanır:

| Sınıf | Hesap | Örnek (süre 5 dk, 3 adet) |
|---|---|---|
| `Yemek` | Taban sınıftaki hesabı kullanır: süre × adet | 15 dk |
| `Icecek` | süre + (adet − 1) | 7 dk |
| `Tatli` | Hazır olduğu için adet süreyi değiştirmez | 5 dk |

Sipariş ekranı kalemlerin türüne bakmadan `TahminiHazirlikDk` metodunu çağırır ve en uzun süreyi gösterir (`SiparisServisi.TahminiHazirlikDk`).

`Alerjen` bit bayraklı (`[Flags]`) bir enum'dur. Bir üründe birden fazla alerjen olabilir ve hepsi tek sayı olarak saklanır.

## 2. İndirim kuralları

Her indirim `IIndirimKurali` arayüzünü uygulayan ayrı bir sınıftır. `IndirimServisi` kuralları bir listede tutar ve sırayla uygular: önce happy hour, kalan tutara kupon. Yeni bir indirim türü eklemek için yeni bir sınıf yazıp listeye eklemek yeter.

```mermaid
classDiagram
    class IIndirimKurali {
        <<interface>>
        +string Ad
        +IndirimHesapla(Siparis siparis, decimal tutar) decimal
    }
    class HappyHourIndirimi {
        +IndirimHesapla(Siparis siparis, decimal tutar) decimal
    }
    class KuponIndirimi {
        +IndirimHesapla(Siparis siparis, decimal tutar) decimal
    }
    class IndirimServisi {
        -List~IIndirimKurali~ _kurallar
        +TutarlariHesapla(Siparis siparis)
        +IndirimDokumu(Siparis siparis) Dictionary
    }
    IIndirimKurali <|.. HappyHourIndirimi
    IIndirimKurali <|.. KuponIndirimi
    IndirimServisi o-- IIndirimKurali : sırayla uygular
```

Örnek: ara toplam 100 TL, happy hour %20 ile 80 TL olur, %10 kupon bu 80 TL'ye uygulanır ve toplam 72 TL çıkar.

## 3. Ödeme yöntemleri

`SiparisServisi.OdemeAl` ödemenin nakit mi kart mı olduğunu bilmez, yalnızca `IOdemeYontemi` alır. Fark `Hesapla` metodundadır.

```mermaid
classDiagram
    class IOdemeYontemi {
        <<interface>>
        +OdemeYontemi Yontem
        +Hesapla(decimal kalanTutar, decimal verilenTutar) OdemeSonucu
    }
    class NakitOdeme {
        +Hesapla(decimal kalanTutar, decimal verilenTutar) OdemeSonucu
    }
    class KartOdeme {
        +Hesapla(decimal kalanTutar, decimal verilenTutar) OdemeSonucu
    }
    class OdemeSonucu {
        +decimal SayilanTutar
        +decimal ParaUstu
    }
    class SiparisServisi {
        +OdemeAl(int siparisId, IOdemeYontemi yontem, decimal verilenTutar) OdemeSonucu
    }
    IOdemeYontemi <|.. NakitOdeme
    IOdemeYontemi <|.. KartOdeme
    IOdemeYontemi ..> OdemeSonucu
    SiparisServisi ..> IOdemeYontemi
```

- `NakitOdeme`: verilen para kalan tutardan fazlaysa farkı para üstü olarak döndürür.
- `KartOdeme`: kalan tutardan fazla ödemeyi kabul etmez, `GecersizOdemeException` fırlatır.

## 4. Yapay zeka servisleri

Ekranlar ve asistan sınıfları yalnızca `IAiService` arayüzünü tanır. Arayüzü uygulayan üç sınıf var:

- `GeminiAiService`: Gemini API'ye istek gönderir.
- `YedekAiService`: internete çıkmaz, kelime eşleştirmeyle cevap verir.
- `YedekliAiService`: kendisi cevap üretmez, başka iki `IAiService` nesnesini sarar (decorator). Önce asıl servisi dener; anahtar yoksa, süre dolarsa ya da cevap geçersizse yedeğe geçer ve nedenini sonuca yazar.

```mermaid
classDiagram
    class IAiService {
        <<interface>>
        +MenuOnerisiAlAsync(string istek, IReadOnlyList~MenuUrunu~ menu)
        +RaporNiyetiBelirleAsync(string soru)
        +RaporuAnlatAsync(string soru, string hesaplananSonuc)
    }
    class GeminiAiService
    class YedekAiService
    class YedekliAiService {
        -IAiService _asil
        -IAiService _yedek
    }
    class AiSonucu~T~ {
        +T Deger
        +AiKaynagi Kaynak
        +string YedekNedeni
    }
    class MenuAsistani {
        +OneriAlAsync(string istek, Alerjen haricAlerjenler)
    }
    class RaporAsistani {
        +CevaplaAsync(string soru, DateTime bugun)
    }
    IAiService <|.. GeminiAiService
    IAiService <|.. YedekAiService
    IAiService <|.. YedekliAiService
    YedekliAiService o-- IAiService : asıl ve yedek
    IAiService ..> AiSonucu
    MenuAsistani --> IAiService
    RaporAsistani --> IAiService
```

Program açılırken servis şöyle kurulur (`Cafe.UI/Uygulama.cs`):

```csharp
AiServisi = new YedekliAiService(new GeminiAiService(Http, geminiAyarlari), new YedekAiService());
```

Her metot `AiSonucu<T>` döndürür. İçindeki `Kaynak` alanı cevabın Gemini'den mi yedekten mi geldiğini söyler, ekrandaki etiket buna göre yazılır. `MenuAsistani` ve `RaporAsistani` yapay zekadan gelen cevabı olduğu gibi kullanmaz; önce denetler (menüde olmayan ürün atılır, rapor türü ve gün sayısı sınır içinde olmalı).

## 5. Repository ve CrudController

`Repository<T>` bir tablo için temel veri işlemlerini yapar. `CrudController<T>` onu `IRepository<T>` arayüzü üzerinden kullanır ve silme kuralını tek yerde uygular: başka kayıtlarda kullanılan kayıt silinmez, pasif yapılır. `T` için `IPasiflestirilebilir` şartı vardır, çünkü kural `Aktif` alanına ihtiyaç duyar.

```mermaid
classDiagram
    class IRepository~T~ {
        <<interface>>
        +HepsiniGetir() List~T~
        +IdIleGetir(int id) T
        +Bul(kosul) List~T~
        +Ekle(T kayit)
        +Guncelle(T kayit)
        +Sil(T kayit)
        +Kaydet()
    }
    class Repository~T~ {
        -CafeDbContext _context
    }
    class CrudController~T~ {
        -IRepository~T~ _repository
        +Listele(bool sadeceAktif) List~T~
        +Getir(int id) T
        +Ekle(T kayit)
        +Guncelle(T kayit)
        +Sil(T kayit) SilmeSonucu
    }
    class SilmeSonucu {
        <<enumeration>>
        Silindi
        Pasiflestirildi
    }
    IRepository <|.. Repository
    CrudController --> IRepository
    CrudController ..> SilmeSonucu
```

Silinmesi de pasif yapılması da yasak olan durumlarda (aktif ürünü olan kategori, aktif bir ürünün reçetesindeki malzeme, boş olmayan masa) `Sil` metodu `SilmeEngellendiException` fırlatır.

## 6. Tanım ekranları

Yedi tanım ekranı aynı düzeni kullanır: üstte Yeni / Kaydet / Sil / Yenile düğmeleri, solda liste, sağda alanlar. Bu ortak kısım `BaseCrudForm` içindedir. Alt formlar dört `virtual` metodu ezer ve kendi `CrudController<T>` nesnesini kullanır.

```mermaid
classDiagram
    class BaseCrudForm {
        #VerileriYukle()
        #KaydiGoster(object kayit)
        #KaydiKaydet()
        #SeciliKaydiSil() SilmeSonucu
        #object SeciliKayit
    }
    BaseCrudForm <|-- KategoriForm
    BaseCrudForm <|-- UrunForm
    BaseCrudForm <|-- MalzemeForm
    BaseCrudForm <|-- KuponForm
    BaseCrudForm <|-- MusteriForm
    BaseCrudForm <|-- PersonelForm
    BaseCrudForm <|-- MasaForm
    class CrudController~T~ {
        +Sil(T kayit) SilmeSonucu
    }
    KategoriForm --> CrudController : Kategori
    UrunForm --> CrudController : Urun
    MalzemeForm --> CrudController : Malzeme
```

Şemada üç formun `CrudController` bağlantısı gösterildi, diğer dördü de aynı şekildedir.

`BaseCrudForm` generic değildir (`BaseCrudForm<T>` yapılmadı), çünkü Visual Studio form tasarımcısı generic taban formları açamıyor. Tür bilgisi alt formdaki `CrudController<T>` alanında durur.

Sipariş ekranı (`SiparisForm`), rapor ekranı (`RaporForm`) ve ana ekran (`AnaForm`) bu düzene uymadığı için `BaseCrudForm`'dan türemez.
