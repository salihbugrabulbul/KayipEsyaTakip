# Kayıp Eşya ve Teslim Takibi

Nesne Yönelimli Programlama dönem projesi. Kampüs kayıp eşya bürosu için bir Windows Forms uygulamasıdır. Görevli şunları yapar:

- bulunan eşyaları kaydeder, düzenler ve arar,
- eşyasını kaybeden kişilerin **kayıp ilanlarını** alır ve bulunan eşyalarla **otomatik eşleşme önerileri** görür,
- eşyayı kategorisine uygun kanıtla sahibine teslim eder,
- saklama süresi dolan eşyaları elden çıkarır (yalnızca yönetici),
- görevli hesaplarını yönetir (yalnızca yönetici),
- büronun durumunu istatistiklerle izler.

| | |
|---|---|
| Öğrenci | **Salih Buğra Bülbül** - 132530008 |
| Grup | [Grup kodu, ör. G06] |
| GitHub Projects panosu | [pano bağlantısı] |

## Kullanılan teknolojiler

- C# 12, .NET 8, Windows Forms
- MySQL 8 (bölüm sunucusu), `MySqlConnector` 2.6.1, MySQL Workbench
- Visual Studio 2022

## Çözüm yapısı

```
KayipEsyaTakip.sln
├─ src/
│  ├─ KayipEsya.Entities   BulunanEsya, KayipIlani, Gorevli, EsyaKategorisi (+3 alt sınıf), TeslimKaydi, EldenCikarmaKaydi
│  ├─ KayipEsya.DAL        IEsyaDeposu, IIlanDeposu, IGorevliDeposu; MySQL ve bellek (örnek veri) uygulamaları; DepoSeti
│  ├─ KayipEsya.BLL        EsyaServisi, IlanServisi, GirisServisi, GorevliServisi, IstatistikServisi,
│  │                       Eslestirici + 5 eşleşme kuralı
│  └─ KayipEsya.UI         Tema (ortak görünüm), AnaForm (menülü ana pencere)
│                          Sayfalar: EsyalarSayfasi, IlanlarSayfasi, IstatistikSayfasi, GorevlilerSayfasi
│                          Pencereler: BaglantiFormu, GirisFormu, EsyaKayitForm, IlanKayitForm, TeslimForm,
│                                      EldenCikarmaForm, GorevliForm, ParolaForm
├─ tests/
│  └─ KayipEsya.Senaryolar 25 senaryoyu (95 kontrol) otomatik çalıştıran konsol projesi
├─ database/               00_veritabani.sql, 01_tablolar.sql, 02_ornek_veri.sql, 03_kontrol.sql
└─ docs/                   kapsam ve iş kuralları, sınıf ve veri modeli, senaryolar
```

Katmanlar arasındaki bağımlılık: `UI → BLL → DAL → Entities`. Form ve sayfalar iş kuralı içermez. Değerleri servise iletir, sonucu gösterir ve listeyi yeniler.

## Kurulum

1. Depoyu klonlayın ve `KayipEsyaTakip.sln` dosyasını Visual Studio 2022 ile açın. ".NET masaüstü geliştirme" iş yükü ve .NET 8 SDK kurulu olmalıdır. `MySqlConnector` NuGet paketi ilk derlemede kendiliğinden iner.
2. Çözüm Gezgini'nde `KayipEsya.UI` projesine sağ tıklayın ve **Başlangıç Projesi Olarak Ayarla**'yı seçin. Ardından F5'e basın.
3. Program doğrudan **şifresiz ana ekranla**, bellekteki örnek kayıtlarla açılır (program kapanınca değişiklikler silinir). Bölüm MySQL sunucusuna geçmek için sol menüdeki **Veritabanına bağlan** düğmesine basılır (aşağıdaki kurulumdan sonra).
4. Ana ekranda eşya listesi, kayıp bildirimi ve ilan sorgulama buradan herkese açıktır. Yönetim için sol alttaki **Görevli girişi**'ne basıp örnek hesaplardan biriyle girin:

| Kullanıcı adı | Parola | Rol |
|---|---|---|
| `yonetici` | `Yonetici123` | Yönetici: elden çıkarma ve hesap yönetimi yapabilir |
| `gorevli` | `Gorevli123` | Görevli |

Bu hesaplar yalnızca deneme içindir. Sunumdan sonra **Görevliler** sayfasından yeni hesaplar açın ve örnek hesapları pasife alın.

### MySQL veritabanını kurma

Fakülte dışındaysanız önce üniversitenin VPN bağlantısını açın. MySQL Workbench'te bölüm sunucusuna kişisel kullanıcı adınız (öğrenci numaranız) ve parolanızla bağlanın. Betikleri sırayla çalıştırın:

| Sıra | Dosya | Ne yapar? |
|---|---|---|
| 1 | `database/00_veritabani.sql` | Bölümün açtığı hazır veritabanını (`db_ogrencino`) seçer. Öğrenci hesabı yeni veritabanı açamaz. |
| 2 | `database/01_tablolar.sql` | `kategori`, `gorevli`, `esya`, `teslim_kaydi` ve `kayip_ilani` tablolarını, anahtarları ve kısıtları oluşturur. |
| 3 | `database/02_ornek_veri.sql` | 3 kategori, 2 görevli hesabı, 7 eşya ve 3 kayıp ilanı ekler. İki kez çalıştırılırsa kayıtlar çoğalmaz. |
| 4 | `database/03_kontrol.sql` | Salt okunur. Senaryolardan sonra tablolardaki durumu kontrol etmek için kullanılır. |

Her betiğin başındaki `SELECT DATABASE()` sonucu kendi veritabanınızın adı olmalıdır. NULL veya başka bir ad görürseniz durun.

### Uygulamayı MySQL'e bağlama

Ana ekranda **Veritabanına bağlan**'a basın. Açılan bağlantı ekranına sunucu adresini, bölümün verdiği portu, veritabanının tam adını, kullanıcı adınızı ve parolanızı yazın. Önce **Bağlantıyı Sına**'ya, ardından **Bağlan**'a basın. Sol menünün altında "MySQL - veritabanı adı" yazmalıdır.

Her açılışta aynı bilgileri yazmamak için `src/KayipEsya.UI/baglanti.ornek.json` dosyasını aynı klasöre `baglanti.json` adıyla kopyalayıp doldurabilirsiniz:

```json
{
  "Sunucu": "SUNUCU_ADRESI",
  "Port": 3306,
  "Veritabani": "db_OGRENCINO",
  "Kullanici": "KULLANICI_ADI"
}
```

**MySQL parolası hiçbir dosyada tutulmaz.** Parolayı her açılışta bağlantı ekranında girin. `baglanti.json` dosyası `.gitignore`'dadır ve depoya gönderilmez.

## Kısa kullanım

Uygulama açılınca (bağlantı seçildikten sonra) **şifresiz ana ekran** gelir. Burada herkes:
- büroda sahibini bekleyen eşyaları görür ve arar (tarif, renk, seri no gibi bilgiler gizlidir; teslimde sahibin söylemesi istenir),
- **Kayıp eşya bildir** ile kendi kayıp ilanını bırakır ve `KI-0004` gibi bir ilan numarası alır,
- **İlanımı sorgula** ile ilan numarası ve telefonuyla "Eşyam bulundu mu?" diye bakar.

Görevli ve yönetici, sol alttaki **Görevli girişi** ile yönetim penceresine geçer. Orada sayfalar arasında soldaki menüden geçilir; **Oturumu kapat** ana ekrana döndürür.

- **Eşyalar:** Üstteki kartlar bekleyen eşya, süresi dolan eşya, açık ilan sayısını ve sahibine ulaşma oranını gösterir. Arama kutusuna takip numarası (`KE-0002`, `ke2`), eşya adı, renk ya da yer yazılır. Liste yazarken süzülür. Durumlar renkli etiketlerle görünür. Bir satır seçilince sağdaki panelde ayrıntılar ve şu düğmeler çıkar:
  - **Sahibine teslim et** (satıra çift tıklamak da olur),
  - **Düzenle** (yalnızca bekleyen eşyalar için),
  - **Elden çıkar** (yalnızca yönetici).

  Eşya açık bir ilana benziyorsa panelde mavi bir kutu çıkar. Kutuya tıklanınca o ilan açılır.
- **+ Yeni eşya:** Elektronik eşyada seri no, kimlik belgesinde belgedeki T.C. no alanı açılır. Eşya bekleyen bir ilana benziyorsa program hemen haber verir.
- **Kayıp ilanları:** Bir ilan seçince alttaki tabloda benzer eşyalar puan ve gerekçeyle görünür. Örnek: "Ad benzer: cüzdan; Renk aynı". Doğru eşyayı seçip **Seçili eşyayla eşleştir**'e basın. Sahip gelince **Eşleşen eşyayı sahibine teslim et**'e basın. Açık ilanlar düzenlenebilir veya kapatılabilir.
- **İstatistikler:** Kategorilere göre sayılar, sahibine ulaşma oranı, ortalama teslim süresi, en çok eşya bulunan yerler.
- **Görevliler** (yalnızca yönetici): Yeni hesap açma, pasife alma, aktif etme.
- **Parolamı değiştir / Oturumu kapat:** Menünün altındadır. Oturum kapatılınca şifresiz ana ekrana dönülür.

## İş kuralları (özet)

| No | Kural |
|---|---|
| K1 | Ad, kategori ve yer zorunludur. Bulunma tarihi ileri olamaz. |
| K2 | Kimlik belgesi kaydında belgedeki 11 haneli T.C. no zorunludur. |
| K3 | Yalnızca bekleyen eşya teslim edilir. Bir eşya bir kez teslim edilir (veri tabanında da `UNIQUE`). |
| K4 | Teslim alanın adı, T.C. no'su ve telefonu zorunludur. |
| K5 | Kategori şartı: kimlik → T.C. no eşleşmesi, elektronik → seri no eşleşmesi, genel → en az 10 karakterlik tarif. |
| K6 | Saklama süresi (genel 90, elektronik 180, kimlik 30 gün) dolmadan elden çıkarılamaz. |
| K7 | Elden çıkarmayı yalnızca yönetici yapabilir. |
| K8 | Elden çıkarmada açıklama zorunludur. İlanla eşleşmiş eşya elden çıkarılamaz. |
| K9 | Elden çıkarma türü kategoriye uygun olmalıdır (kimlik belgesi → yalnızca kuruma iade). |
| K10 | Yalnızca açık ilan, aynı kategorideki bekleyen eşyayla eşleşir. Bir eşya en fazla bir ilana bağlanır (veri tabanında da `UNIQUE`). |
| K11 | Aday olmak için eşya kayıptan en fazla 1 gün önce bulunmuş olmalı, kimlik no'ları tutmalı ve puan en az 35 olmalıdır. |
| K12 | İlan sahibinin adı ve telefonu zorunludur. Kimlik ilanında T.C. no zorunludur. |
| K13 | Yalnızca bekleyen eşya düzenlenir. İlanla eşleşmiş eşyanın kategorisi değişmez. |
| K14 | Yalnızca açık ilan düzenlenir. |
| K15 | Görevli eklemeyi ve pasife almayı yalnızca yönetici yapar. |
| K16 | Kullanıcı adı 3-30 karakter, küçük harf/rakam/nokta/alt çizgi, benzersiz. Parola en az 8 karakter, harf ve rakam içerir. |
| K17 | Yönetici kendini pasife alamaz. En az bir aktif yönetici kalır. |
| K18 | Parola değiştirmek için mevcut parola doğru girilmelidir. Yeni parola eskisiyle aynı olamaz. |
| K19 | Şifresiz ana ekranda herkes bekleyen eşyaları görür; tarif, renk, seri no, kimlik no ve bulan kişi gösterilmez. |
| K20 | Aynı telefonla en fazla 3 açık ilan bırakılabilir. |
| K21 | İlan sorgusunda ilan no ve telefon birlikte doğru olmalıdır. |

Ayrıntılar ve örnekler `docs/kapsam.md`, sınıf diyagramları `docs/sinif-ve-veri-modeli.md`, senaryolar `docs/senaryolar.md` dosyalarındadır.

## Senaryoları çalıştırma

```
dotnet run --project tests/KayipEsya.Senaryolar
```

## Sürümler

| Etiket | Commit | Açıklama |
|---|---|---|
| v1.0 | [teslimde doldurulacak] | Teslim edilen son çalışan sürüm |

Depoya yüklenmeden önceki geliştirme aşamaları:
1. Sınıflar, iş kuralları, WinForms ekranları, bellek deposu
2. MySQL bağlantısı
3. Görevli girişi, kayıp ilanı ve eşleştirme, elden çıkarma türü, istatistikler
4. Yeni arayüz (menülü pencere, tema), kayıt düzenleme, görevli yönetimi, parola değiştirme
5. Şifresiz ana ekran: herkese açık eşya listesi, ziyaretçi ilanı bırakma ve ilan sorgulama

## Katkılar

| Issue | PR | Açıklama |
|---|---|---|
| [#1](#) | [#2](#) | [doldurun] |
