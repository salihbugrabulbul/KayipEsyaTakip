# Sınıf ve veri modeli

GitHub, aşağıdaki Mermaid diyagramlarını otomatik olarak çizer.

## Model sınıfları (Entities)

```mermaid
classDiagram
    direction LR

    class EsyaKategorisi {
        <<abstract>>
        +int Id
        +string Ad
        +int SaklamaGunu
        +string Kod
        +string TeslimSarti
        +IzinVerilenCikarmaTurleri
        +TeslimDogrula(esya, bilgi) string
        +KayitDogrula(esya) string
    }
    class GenelKategori
    class ElektronikKategori
    class KimlikBelgesiKategori
    EsyaKategorisi <|-- GenelKategori
    EsyaKategorisi <|-- ElektronikKategori
    EsyaKategorisi <|-- KimlikBelgesiKategori

    class BulunanEsya {
        +int Id
        +string TakipNo
        +string Ad
        +string BulunduguYer
        +DateTime BulunmaTarihi
        +string SeriNo
        +string BelgeKimlikNo
        +int KaydedenGorevliId
        +EsyaDurumu Durum
        +TeslimEt(kayit)
        +EldenCikar(kayit)
    }
    class TeslimKaydi {
        +string AdSoyad
        +string KimlikNo
        +string Telefon
        +DateTime TeslimTarihi
        +int TeslimEdenGorevliId
    }
    class EldenCikarmaKaydi {
        +DateTime Tarih
        +EldenCikarmaTuru Tur
        +string Aciklama
        +int GorevliId
    }
    class KayipIlani {
        +int Id
        +string IlanNo
        +string EsyaAdi
        +DateTime KayipTarihi
        +string SahipAdSoyad
        +string SahipTelefon
        +string SahipKimlikNo
        +IlanDurumu Durum
        +int EslesenEsyaId
        +Eslestir(esya, zaman)
        +Kapat()
    }
    class Gorevli {
        +int Id
        +string KullaniciAdi
        +string AdSoyad
        +GorevliRolu Rol
        +bool EldenCikarabilirMi
    }

    BulunanEsya "N" --> "1" EsyaKategorisi : Kategori
    BulunanEsya "1" --> "0..1" TeslimKaydi : Teslim
    BulunanEsya "1" --> "0..1" EldenCikarmaKaydi : EldenCikarma
    KayipIlani "N" --> "1" EsyaKategorisi : Kategori
    KayipIlani "0..1" --> "0..1" BulunanEsya : EslesenEsyaId
    Gorevli "1" <-- "N" BulunanEsya : kaydeden
```

## İş mantığı ve veri erişimi

```mermaid
classDiagram
    direction LR

    class IEslesmeKurali {
        <<interface>>
        +Puanla(ilan, esya) EslesmeKatkisi
    }
    class AdBenzerligiKurali
    class RenkKurali
    class YerKurali
    class TarihYakinligiKurali
    class KimlikNoKurali
    IEslesmeKurali <|.. AdBenzerligiKurali
    IEslesmeKurali <|.. RenkKurali
    IEslesmeKurali <|.. YerKurali
    IEslesmeKurali <|.. TarihYakinligiKurali
    IEslesmeKurali <|.. KimlikNoKurali

    class Eslestirici {
        +Karsilastir(ilan, esya) EslesmeAdayi
        +AdaylariBul(ilan, esyalar)
        +AdaylariBul(esya, ilanlar)
    }
    Eslestirici o-- IEslesmeKurali : kurallar

    class EsyaServisi {
        +EsyaKaydet(esya)
        +EsyaGuncelle(esya)
        +Ara(metin, kategoriId, durum)
        +TeslimEt(esyaId, bilgi)
        +EldenCikar(esyaId, tur, aciklama)
    }
    class IlanServisi {
        +IlanKaydet(ilan)
        +IlanGuncelle(ilan)
        +AdaylariGetir(ilanId)
        +EsyaIcinAcikIlanlar(esyaId)
        +Eslestir(ilanId, esyaId)
        +Kapat(ilanId)
    }
    class GirisServisi {
        +GirisYap(kullaniciAdi, parola)
    }
    class GorevliServisi {
        +GorevliEkle(...)
        +AktiflikDegistir(id, aktif)
        +ParolaDegistir(eski, yeni, tekrar)
    }
    class IstatistikServisi {
        +Hesapla() BuroIstatistigi
    }
    class ZiyaretciServisi {
        +BekleyenEsyalar(arama, kategoriId)
        +IlanBirak(ilan)
        +IlanSorgula(ilanNo, telefon)
    }
    IlanServisi --> Eslestirici
    ZiyaretciServisi --> Eslestirici

    class IEsyaDeposu {
        <<interface>>
    }
    class IIlanDeposu {
        <<interface>>
    }
    class IGorevliDeposu {
        <<interface>>
    }
    class MySqlEsyaDeposu
    class MySqlIlanDeposu
    class MySqlGorevliDeposu
    class BellekEsyaDeposu
    class BellekIlanDeposu
    class BellekGorevliDeposu
    IEsyaDeposu <|.. MySqlEsyaDeposu
    IEsyaDeposu <|.. BellekEsyaDeposu
    IIlanDeposu <|.. MySqlIlanDeposu
    IIlanDeposu <|.. BellekIlanDeposu
    IGorevliDeposu <|.. MySqlGorevliDeposu
    IGorevliDeposu <|.. BellekGorevliDeposu

    EsyaServisi --> IEsyaDeposu
    EsyaServisi --> IIlanDeposu
    IlanServisi --> IIlanDeposu
    IlanServisi --> IEsyaDeposu
    GirisServisi --> IGorevliDeposu
    GorevliServisi --> IGorevliDeposu
    IstatistikServisi --> IEsyaDeposu
    ZiyaretciServisi --> IIlanDeposu
    ZiyaretciServisi --> IEsyaDeposu
```

## NYP kavramlarının projedeki karşılığı

| Kavram | Projedeki yeri |
|---|---|
| Sınıf ve nesne | Büroya gelen her eşya bir `BulunanEsya`, her ilan bir `KayipIlani`, her çalışan bir `Gorevli` nesnesidir. |
| Kapsülleme | `BulunanEsya.Durum`, `Teslim`, `EldenCikarma` ve `KayipIlani.Durum`, `EslesenEsyaId` özellikleri `private set` ile korunur. Bunlar yalnızca `TeslimEt()`, `EldenCikar()`, `Eslestir()` ve `Kapat()` metotlarıyla, kurallara uyulduğunda değişir. Parola yalnızca özet olarak tutulur. |
| Soyutlama | `IEsyaDeposu`, `IIlanDeposu` ve `IGorevliDeposu` hangi işlemlerin sunulduğunu tanımlar. MySQL ile nasıl yapılacakları `MySql...Deposu` sınıflarındadır. `EsyaKategorisi` soyut sınıftır. |
| Kalıtım | `GenelKategori`, `ElektronikKategori` ve `KimlikBelgesiKategori` sınıfları `EsyaKategorisi`'nden türer. |
| Çok biçimlilik (1) | `esya.Kategori.TeslimDogrula(esya, bilgi)` her eşya için aynı çağrıdır. Kimlikte T.C. no, elektronikte seri no, genelde tarif kontrol edilir. `IzinVerilenCikarmaTurleri` kimlik belgesinde yalnızca "kuruma iade" döndürür. |
| Çok biçimlilik (2) | `Eslestirici`, `IEslesmeKurali` arayüzünü uygulayan beş kuralı aynı döngüyle çağırır: `kurallar.Select(k => k.Puanla(ilan, esya))`. Yeni bir ölçüt eklemek için yeni bir sınıf yazmak yeterlidir, `Eslestirici`'ye dokunmak gerekmez. |
| Sınıflar arası ilişki | Eşya → kategori (N-1), eşya → teslim kaydı (1-0..1), eşya → elden çıkarma kaydı (1-0..1), ilan → eşleşen eşya (0..1-0..1), eşya/teslim/ilan → görevli (N-1). |

```csharp
// Eslestirici.Karsilastir() içinde: aynı çağrı, her kural kendi ölçütüne bakar
var katkilar = _kurallar.Select(k => k.Puanla(ilan, esya)).OfType<EslesmeKatkisi>().ToList();
```

## Veri tabanı (ER)

Tablolar `database/01_tablolar.sql` betiğiyle MySQL 8'de oluşturulur.

```mermaid
erDiagram
    kategori ||--o{ esya : "içerir"
    kategori ||--o{ kayip_ilani : "içerir"
    esya ||--o| teslim_kaydi : "teslim edilir"
    esya |o--o| kayip_ilani : "eşleşir"
    gorevli ||--o{ esya : "kaydeder / elden çıkarır"
    gorevli ||--o{ teslim_kaydi : "teslim eder"
    gorevli ||--o{ kayip_ilani : "kaydeder"

    kategori {
        int id PK
        varchar kod UK
        varchar ad
        int saklama_gunu
    }
    gorevli {
        int id PK
        varchar kullanici_adi UK
        varchar ad_soyad
        tinyint rol
        binary parola_ozeti
        binary tuz
        tinyint aktif
    }
    esya {
        int id PK
        int kategori_id FK
        varchar ad
        varchar renk
        varchar bulundugu_yer
        date bulunma_tarihi
        varchar seri_no
        char belge_kimlik_no
        tinyint durum
        int kaydeden_gorevli_id FK
        date elden_cikarma_tarihi
        tinyint elden_cikarma_turu
        varchar elden_cikarma_aciklamasi
        int elden_cikaran_gorevli_id FK
    }
    teslim_kaydi {
        int id PK
        int esya_id FK "UNIQUE"
        varchar ad_soyad
        char kimlik_no
        varchar telefon
        datetime teslim_tarihi
        int teslim_eden_gorevli_id FK
    }
    kayip_ilani {
        int id PK
        int kategori_id FK
        varchar esya_adi
        varchar renk
        varchar kaybettigi_yer
        date kayip_tarihi
        varchar sahip_ad_soyad
        varchar sahip_telefon
        char sahip_kimlik_no
        tinyint durum
        int eslesen_esya_id FK "UNIQUE"
        int kaydeden_gorevli_id FK
    }
```

`kategori.kod` değeri `KategoriFabrikasi` tarafından doğru alt sınıfa eşlenir. Saklama süresi kodda sabit değildir, kategori satırından okunur.
