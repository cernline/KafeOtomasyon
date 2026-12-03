# Veritabanı ER Şeması

Veritabanında 12 tablo var. Şema EF Core migration'ları ile oluşturuluyor (`Cafe.Data/Migrations`).

Şemada sınıf adları kullanıldı. Veritabanındaki tablo adları bunların çoğuludur: `Kategoriler`, `Urunler`, `Malzemeler`, `UrunMalzemeleri`, `Masalar`, `Personeller`, `Musteriler`, `Kuponlar`, `Siparisler`, `SiparisKalemleri`, `Odemeler`, `StokHareketleri`.

```mermaid
erDiagram
    Kategori ||--o{ Urun : "icerir"
    Urun ||--o{ UrunMalzeme : "recete"
    Malzeme ||--o{ UrunMalzeme : "kullanilir"
    Malzeme ||--o{ StokHareketi : "hareket"
    Masa ||--o{ Siparis : "acilir"
    Personel ||--o{ Siparis : "alir"
    Musteri |o--o{ Siparis : "verir"
    Kupon |o--o{ Siparis : "uygulanir"
    Siparis ||--o{ SiparisKalemi : "kalem"
    Urun ||--o{ SiparisKalemi : "satilir"
    Siparis ||--o{ Odeme : "odeme"
    Siparis |o--o{ StokHareketi : "ilgili"

    Kategori {
        int Id PK
        string Ad
        bool Aktif
    }
    Urun {
        int Id PK
        string Ad
        decimal Fiyat
        int KategoriId FK
        int UrunTipi
        int HazirlamaSuresi
        bool Aktif
        int Alerjenler
        string Aciklama
        int Boy
        bool SicakMi
    }
    Malzeme {
        int Id PK
        string Ad
        string Birim
        decimal StokMiktari
        decimal KritikSeviye
        bool Aktif
    }
    UrunMalzeme {
        int UrunId PK, FK
        int MalzemeId PK, FK
        decimal Miktar
    }
    Masa {
        int Id PK
        int No UK
        int Kapasite
        int Durum
        bool Aktif
    }
    Personel {
        int Id PK
        string Ad
        string Rol
        bool Aktif
    }
    Musteri {
        int Id PK
        string Ad
        string Telefon
        bool Aktif
    }
    Kupon {
        int Id PK
        string Kod UK
        decimal Oran
        datetime BitisTarihi
        bool Aktif
    }
    Siparis {
        int Id PK
        int MasaId FK
        int PersonelId FK
        int MusteriId FK
        int KuponId FK
        datetime Acilis
        datetime Kapanis
        int Durum
        decimal AraToplam
        decimal Indirim
        decimal Kdv
        decimal Toplam
    }
    SiparisKalemi {
        int Id PK
        int SiparisId FK
        int UrunId FK
        int Adet
        decimal BirimFiyat
    }
    Odeme {
        int Id PK
        int SiparisId FK
        int Yontem
        decimal Tutar
        datetime Tarih
    }
    StokHareketi {
        int Id PK
        int MalzemeId FK
        decimal Miktar
        int Tip
        datetime Tarih
        int SiparisId FK
        string Aciklama
    }
```

## İlişkiler

- **Kategori - Urun (1-N):** her ürün bir kategoriye bağlı.
- **Urun - Malzeme (N-N):** `UrunMalzeme` bağ tablosu ürünün reçetesini tutar (hangi malzemeden ne kadar).
- **Malzeme - StokHareketi (1-N):** stoğu değiştiren her işlem bir hareket olarak yazılır. `Malzeme.StokMiktari` hareketlerin toplamına eşittir.
- **Siparis - SiparisKalemi / Odeme (1-N):** bir siparişte birden fazla ürün satırı ve birden fazla ödeme olabilir.
- **Masa, Personel, Musteri, Kupon - Siparis (1-N):** müşteri ve kupon isteğe bağlıdır (boş olabilir).

`Urun` tablosu `Icecek`, `Yemek` ve `Tatli` sınıflarının üçünü de tutar; hangisi olduğu `UrunTipi` sütunundan anlaşılır. `Boy` ve `SicakMi` yalnızca içeceklerde doludur. Sınıfların kendisi için: [sinif-semasi.md](sinif-semasi.md)

## Silme kuralları

- Başka tabloda kullanılmayan kayıt gerçekten silinir.
- Başka tabloda kullanılan kayıt silinmez, `Aktif = false` yapılır. Pasif kayıt yeni işlemlerde görünmez ama geçmiş siparişlerde adıyla kalır.
- Aktif ürünü olan kategori, aktif bir ürünün reçetesindeki malzeme ve boş olmayan masa ne silinir ne pasifleştirilir.
- Ürün silinince reçete satırları da birlikte silinir (cascade). Diğer bütün ilişkilerde silme engellidir (restrict).
- Sipariş hiçbir zaman silinmez, iptal edilir.
