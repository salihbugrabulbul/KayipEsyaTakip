# Proje kapsamı: Kayıp Eşya ve Teslim Takibi

## Amaç

Kampüsteki kayıp eşya bürosunda kullanılır. Bulunan bir eşya büroya getirildiğinde kayda alınır. Eşyasını kaybeden biri büroya geldiğinde **kayıp ilanı** bırakır. Sistem ilanları bulunan eşyalarla karşılaştırıp eşleşme önerir. Sahibi, kategorisine uygun kanıtı gösterirse eşya kendisine teslim edilir. Saklama süresi dolduğu hâlde sahibi çıkmayan eşyayı yönetici elden çıkarır: bağışlar, imha eder veya ilgili kuruma iade eder. Büronun durumu istatistik ekranından izlenir.

## Kullanıcılar

| Rol | Yapabildikleri |
|---|---|
| **Görevli** | Giriş yapar. Eşya kaydeder, düzenler, arar, teslim eder. Kayıp ilanı kaydeder, düzenler, eşleştirir, kapatır. İstatistikleri görür. Kendi parolasını değiştirir. |
| **Yönetici** | Görevlinin yaptığı her şeyi yapar. Ayrıca saklama süresi dolan eşyaları **elden çıkarır**, yeni görevli ekler ve hesapları pasife alır. |

| **Ziyaretçi** (şifre yok) | Uygulama açılınca gelen ana ekranda büroda bekleyen eşyaları görür ve arar. Kendi kayıp ilanını bırakır, ilan numarası ve telefonuyla ilanının durumunu sorgular. |

Eşyasını kaybeden kişi ilanını ister kendisi bırakır, ister görevliye söyler. Ziyaretçinin bıraktığı ilanda "kaydeden görevli" boştur; listede "Bildiren: Ziyaretçi" yazar. Her kayıt, teslim ve elden çıkarma işleminde işlemi yapan görevlinin adı tutulur.

## Ekranlar

Uygulama şifresiz bir ana ekranla açılır. Görevli girişinden sonra yönetim penceresi açılır; ikisinde de solda koyu renkli bir menü, sağda içerik vardır. Veri girilen işlemler küçük pencerelerde açılır.

| Ekran | Yapılan iş |
|---|---|
| Bağlantı (`BaglantiFormu`) | Ana ekrandaki **Veritabanına bağlan** düğmesiyle açılır; bölüm MySQL sunucusunun bilgileri ve parola girilir (parola dosyaya yazılmaz). Uygulama bağlanmadan önce örnek veriyle çalışır. |
| Şifresiz ana ekran (`VitrinForm`) | Herkese açık. Büroda bekleyen eşyaların listesi (gizli alanlar olmadan), arama ve kategori süzgeci. Menü: Bulunan eşyalar, Kayıp eşya bildir, İlanımı sorgula, Görevli girişi. |
| Kayıp bildirimi ve sorgu (`ZiyaretciForm`) | Solda kişinin kendi kayıp ilanını bıraktığı form, sağda ilan no + telefonla "Eşyam bulundu mu?" sorgusu. |
| Giriş (`GirisFormu`) | Görevli kullanıcı adı ve parolasıyla giriş yapar. Beş hatalı denemeden sonra uygulama kapanır. |
| Yönetim penceresi (`AnaForm`) | Sol menü: Eşyalar, Kayıp ilanları, İstatistikler, Görevliler (yalnızca yöneticiye görünür), Parolamı değiştir, Oturumu kapat. Oturum kapatılınca şifresiz ana ekrana dönülür. |
| Eşyalar sayfası (`EsyalarSayfasi`) | Üstte özet kartları bulunur: bekleyen, süresi dolan, açık ilan, sahibine ulaşan. Altında arama ve filtre vardır. Liste renkli durum etiketleriyle gösterilir: Bekliyor, Süresi doldu, Teslim edildi, Elden çıkarıldı. Sağdaki ayrıntı panelinde teslim, düzenleme ve elden çıkarma düğmeleri vardır. Eşya bir ilana benziyorsa panel bunu gösterir; tıklanınca ilan açılır. |
| Kayıp ilanları sayfası (`IlanlarSayfasi`) | İlan listesi, seçili ilana benzeyen eşyalar (puan ve gerekçeyle), ilan düzenleme, kapatma, eşleştirme ve eşleşen eşyanın teslimi. |
| İstatistikler sayfası (`IstatistikSayfasi`) | Özet kartları, kategorilere göre tablo, en çok eşya bulunan yerler. |
| Görevliler sayfası (`GorevlilerSayfasi`) | Hesap listesi, yeni görevli ekleme, pasife alma ve aktif etme. |
| Eşya kaydı ve düzenleme (`EsyaKayitForm`) | Bulunan eşya kaydedilir veya bekleyen eşyanın bilgileri düzeltilir. |
| İlan kaydı ve düzenleme (`IlanKayitForm`) | Kaybolan eşyanın ve sahibinin bilgileri girilir veya açık ilan düzeltilir. |
| Teslim (`TeslimForm`) | Teslim alan kişinin bilgileri girilir. Eşya bir ilanla eşleşmişse alanlar ilandan doldurulur. |
| Elden çıkarma (`EldenCikarmaForm`) | Yalnızca kategorinin izin verdiği türler listelenir. Açıklama zorunludur. |
| Yeni görevli (`GorevliForm`), Parola (`ParolaForm`) | Hesap açma ve kendi parolasını değiştirme. |

Görünüm ayarları (renkler, düğme stilleri, tablo görünümü, renkli durum etiketleri) `Tema.cs` dosyasında tek yerde toplanmıştır.

## Durumlar

```
Eşya:   Bekliyor ──TeslimEt()──▶ Teslim edildi
            │
            └────EldenCikar()──▶ Elden çıkarıldı   (süre dolduysa, yalnızca yönetici)

İlan:   Açık ──Eslestir(eşya)──▶ Eşleşti   (sahibine haber verilir, eşya teslim formunda açılır)
          │
          └────Kapat()──────▶ Kapandı      (sahip vazgeçti / eşyasını buldu)
```

Eşya **Teslim edildi** veya **Elden çıkarıldı**, ilan da **Eşleşti** veya **Kapandı** durumuna geçtiğinde işlem tamamlanmış olur. Tamamlanan bir kayıt tekrar değiştirilemez.

## İş kuralları ve somut örnekler

| No | Kural | Örnek |
|---|---|---|
| K1 | Eşya adı, kategori ve bulunduğu yer zorunludur. Bulunma tarihi bugünden ileri olamaz. | Adı boş bırakılan kayıt reddedilir ve tabloya satır eklenmez. |
| K2 | Kimlik belgesi kaydında belgedeki 11 haneli T.C. no zorunludur. | "123" girilen öğrenci kartı reddedilir. |
| K3 | Yalnızca **Bekliyor** durumundaki eşya teslim edilebilir. Bir eşya bir kez teslim edilir. | KE-0003 Ayşe Demir'e teslim edildikten sonra Mehmet Kaya'ya teslim edilmek istenirse reddedilir. |
| K4 | Teslim alanın adı, 11 haneli T.C. no'su ve telefonu zorunludur. | Telefonu "123" girilen teslim reddedilir. |
| K5 | Kategoriye özel teslim şartı sağlanmalıdır. | Kimlik kartı yalnızca belgedeki numaranın sahibine verilir. Seri no'su kayıtlı kulaklık için seri no eşleşmelidir. Genel eşyada en az 10 karakterlik tarif istenir. |
| K6 | Saklama süresi dolmadan eşya elden çıkarılamaz. Süreler: genel eşya 90, elektronik 180, kimlik/kart 30 gün. | 10 günlük sırt çantası elden çıkarılamaz. 120 günlük şemsiye çıkarılabilir. |
| K7 | Elden çıkarmayı yalnızca **yönetici** yapabilir. | "gorevli" hesabıyla giriş yapan kişi şemsiyeyi elden çıkaramaz. Düğme kapalıdır, servis de reddeder. |
| K8 | Elden çıkarmada en az 10 karakterlik açıklama zorunludur. Bir ilanla eşleşmiş eşya elden çıkarılamaz. | Sahibi ilan bırakıp eşleşmiş bir öğrenci kartı, süresi dolsa da elden çıkarılamaz. |
| K9 | Elden çıkarma türü kategoriye uygun olmalıdır. | Kimlik belgesi bağışlanamaz veya imha edilemez, yalnızca ilgili kuruma iade edilir. |
| K10 | Yalnızca **açık** ilan, aynı kategorideki ve bekleyen bir eşyayla eşleştirilir. Bir eşya en fazla bir ilana bağlanır. | KE-0001 ile eşleşmiş bir cüzdan, ikinci bir cüzdan ilanına bağlanamaz. |
| K11 | Eşleşme adayı olmak için eşya kayıp tarihinden en fazla 1 gün önce bulunmuş olmalıdır. Kimlik numaraları varsa aynı olmalıdır. Benzerlik puanı en az 35 olmalıdır. | 30 gün önce bulunan bir cüzdan, 3 gün önce kaybolan cüzdanın adayı değildir. Başkasının T.C. no'sunu taşıyan kart aday gösterilmez. |
| K12 | İlan sahibinin adı ve telefonu zorunludur. Kimlik belgesi ilanında sahibin T.C. no'su zorunludur. | T.C. no'su girilmeyen öğrenci kartı ilanı reddedilir. |
| K13 | Yalnızca **bekleyen** eşya düzenlenebilir. İlanla eşleşmiş eşyanın kategorisi değiştirilemez. | Teslim edilmiş bir kartın bilgileri değiştirilemez. |
| K14 | Yalnızca **açık** ilan düzenlenebilir. | Eşleşmiş bir ilanın telefonu artık değiştirilemez. |
| K15 | Görevli eklemeyi ve hesabı pasife almayı yalnızca yönetici yapabilir. | "gorevli" hesabı yeni hesap açamaz. |
| K16 | Kullanıcı adı 3-30 karakterdir; küçük harf, rakam, nokta ve alt çizgi içerir, benzersizdir. Parola en az 8 karakterdir; harf ve rakam içerir. | "ayşe" (Türkçe karakter) ve "parola" (rakamsız) reddedilir. |
| K17 | Yönetici kendi hesabını pasife alamaz. Sistemde en az bir aktif yönetici kalır. | Tek yönetici kendini kapatamaz. |
| K18 | Parola değiştirmek için mevcut parola doğru girilmelidir. Yeni parola eskisiyle aynı olamaz. | Yanlış mevcut parolayla değişiklik reddedilir. |
| K19 | Şifresiz ana ekranda herkes sahibini bekleyen eşyaları görür: takip no, ad, kategori, bulunduğu yer ve tarih. Tarif, renk, seri no, belgedeki kimlik no ve bulan kişi gösterilmez; teslimde sahibin bunları kendisinin söylemesi istenir. Arama tarifte yapılmaz. | Teslim edilen termos listede yoktur; "200 TL" aramasıyla içinde para olan cüzdan bulunamaz. |
| K20 | Aynı telefon numarasıyla en fazla 3 açık ilan bırakılabilir. | Dördüncü ilan reddedilir; başka telefonla ilan kabul edilir. |
| K21 | İlan sorgusu için ilan numarası ve ilandaki telefon birlikte doğru girilmelidir. Hangisinin yanlış olduğu söylenmez. | Yanlış telefonla `KI-0001` sorgusu ile olmayan `KI-0099` sorgusu aynı mesajı alır. |

**Veri tabanında da korunan kurallar:**
- `teslim_kaydi.esya_id` UNIQUE'tir (K3). `gorevli.kullanici_adi` UNIQUE'tir (K16).
- `kayip_ilani.eslesen_esya_id` UNIQUE'tir (K10). İhlalde MySQL 1062 hatası verir, uygulama bunu kullanıcıya anlaşılır bir mesajla gösterir.
- Durum güncellemeleri `WHERE durum = 1` koşuluyla yapılır. İki görevli aynı anda işlem yaparsa ikincisi reddedilir.
- CHECK kısıtları, elden çıkarılan eşyanın tarih ve türünün dolu olmasını ister.

## Eşleşme puanı

| Ölçüt (kural sınıfı) | Puan |
|---|---|
| Adlarda ortak kelime (`AdBenzerligiKurali`) | 40. Yalnızca açıklamada ortak kelime varsa 20. |
| Renk aynı (`RenkKurali`) | 20 |
| Yer benzer (`YerKurali`) | 15 |
| Kayıptan sonraki 3 gün içinde bulunmuş (`TarihYakinligiKurali`) | 25. 14 gün içinde bulunmuşsa 10. |
| Belgedeki T.C. no ilan sahibininkiyle aynı (`KimlikNoKurali`) | 100 |

Toplam puan en fazla 100'dür. Kelimeler Türkçe harf ve ek farkı gözetilmeden karşılaştırılır: "Cüzdanım" ile "cüzdan" eşleşir.

## Katmanlar

| Katman | Proje | Bu projedeki örnek |
|---|---|---|
| UI / WinForms | `KayipEsya.UI` | `IlanlarSayfasi` seçili ilanı ve eşyayı `IlanServisi.Eslestir()` metoduna iletir, sonucu gösterir. |
| Entities / Model | `KayipEsya.Entities` | `BulunanEsya`, `KayipIlani`, `Gorevli`, `EsyaKategorisi` ve alt sınıfları, `EldenCikarmaKaydi` |
| BLL / İş mantığı | `KayipEsya.BLL` | `EsyaServisi`, `IlanServisi`, `GirisServisi`, `GorevliServisi`, `IstatistikServisi`, `Eslestirici` ve `IEslesmeKurali` sınıfları |
| DAL / Veri erişimi | `KayipEsya.DAL` | `IEsyaDeposu`, `IIlanDeposu`, `IGorevliDeposu`, bunların MySQL ve bellek uygulamaları, `DepoSeti` |

## Güvenlik

- Görevli parolaları **tuzlu PBKDF2-SHA256 özeti** olarak saklanır. Parolanın kendisi hiçbir yerde tutulmaz.
- Giriş hatasında kullanıcı adının mı parolanın mı yanlış olduğu söylenmez.
- MySQL parolası yalnızca bağlantı ekranında girilir, hiçbir dosyaya yazılmaz.
- Bütün SQL komutları parametrelidir.

## Bilinen eksikler / sonraki adımlar

- Kayıt silme yoktur. Yanlış kayıtlar düzenlenir; işlemi tamamlanan kayıtlar geçmiş olarak saklanır.
- Kim, ne zaman, ne yaptı bilgisinin ayrı bir işlem geçmişi ekranı yoktur. Kaydeden, teslim eden ve elden çıkaran görevli her kaydın kendisinde tutulur.
- Eşya fotoğrafı tutulmaz.
- Eşleşen ilan sahibine otomatik SMS veya e-posta gönderilmez. Görevli telefonla haber verir.
