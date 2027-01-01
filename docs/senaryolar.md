# Kullanım senaryoları

Senaryolar üç şekilde denenir:

1. **Otomatik:** `tests/KayipEsya.Senaryolar` projesi senaryoları iş katmanı ve bellek depoları üzerinde çalıştırır. Komut: `dotnet run --project tests/KayipEsya.Senaryolar`. Tarih 20.12.2026 olarak sabitlenmiştir. Çıktısı `senaryo-ciktisi.txt` dosyasındadır. Son çalıştırmada 95 kontrolün 95'i başarılı oldu.
2. **Yerel MySQL 8:** Aynı iş katmanı, MySQL depolarıyla yerel bir MySQL 8 sunucusunda 33 kontrolle denendi. Bu denemede giriş, eşleştirme, UNIQUE ihlali (1062), eşzamanlı teslim, düzenleme, görevli ekleme, pasife alma, parola değiştirme ve ziyaretçi ilanı kontrol edildi, 33 kontrolün hepsi başarılı oldu.
3. **Ekrandan (bölüm sunucusu):** Her senaryo uygulama ekranlarından denenir. "Ekranda gerçekleşen" sütunu o deneme sırasında doldurulur. Reddedilen işlemlerden sonra MySQL Workbench'te `database/03_kontrol.sql` çalıştırılarak tablodaki durumun değişmediği kontrol edilir.

Örnek hesaplar: `yonetici / Yonetici123` (yönetici), `gorevli / Gorevli123` (görevli).

| No | Başlangıç verisi | Adımlar | Beklenen sonuç | Otomatik | Ekranda gerçekleşen |
|---|---|---|---|---|---|
| S1 | Boş liste, "gorevli" girişi | Genel eşya kategorisinde "Cüzdan" kaydedilir. "cüzdan" aranır. | KE-0001 numarası verilir. Kayıt "Bekliyor" olarak görünür. Kaydeden: Murat Çelik. | Başarılı | |
| S2 | Boş liste | Eşya adı boş bırakılarak kaydedilmek istenir. | "Eşya adı boş bırakılamaz." uyarısı çıkar, satır eklenmez. | Başarılı | |
| S3 | Boş liste | (a) Yarının tarihiyle kayıt yapılmak istenir. (b) Kimlik belgesi T.C. no'su "123" girilir. | İkisi de reddedilir. | Başarılı | |
| S4 | Öğrenci kartı (no 12345678950) | Kart 23456789012 no'lu kişiye teslim edilmek istenir. | Reddedilir, durum Bekliyor kalır. | Başarılı | |
| S5 | S4'teki kart | Kart sahibine teslim edilir. Ardından ikinci kez teslim denenir. | İlk teslim başarılı olur ve teslim eden görevli kaydedilir. İkinci teslim reddedilir. | Başarılı | |
| S6 | Kulaklık, seri no GX7K2LP9Q1 | Önce AAAA111111, sonra gx7k2lp9q1 seri no'suyla teslim denenir. | İlki reddedilir. İkincisi büyük/küçük harf farkı önemsenmeden kabul edilir. | Başarılı | |
| S7 | Cüzdan | (a) Tarif "siyah" girilir. (b) Telefon "123" girilir. | İkisi de reddedilir. | Başarılı | |
| S8 | Çanta 10 gün, şemsiye 120 gün önce bulunmuş. "yonetici" girişi. | Süresi dolanlar listelenir. İkisi de "Bağış" olarak elden çıkarılmak istenir. Şemsiye teslim edilmek istenir. | Listede yalnızca şemsiye görünür. Çanta reddedilir. Şemsiye elden çıkarılır, tür ve yapan kaydedilir. Teslim reddedilir. | Başarılı | |
| S9 | Uygulamanın örnek kayıtları | "KE-0002", "ke2", "çanta" aranır. Kategori ve durumla süzülür. | Kulaklık, kulaklık ve sırt çantası bulunur. Genel kategoride 5 kayıt var. Teslim edilmiş tek kayıt termos. | Başarılı | |
| S10 | Örnek hesaplar | Doğru parola, yanlış parola, olmayan kullanıcı ve büyük harfli kullanıcı adıyla giriş denenir. | Doğru parola kabul edilir. Diğer iki hatada aynı mesaj gösterilir. "GOREVLI" kabul edilir. | Başarılı | |
| S11 | Şemsiye 120 gün önce bulunmuş | Önce "gorevli", sonra "yonetici" elden çıkarmayı dener. | Görevli reddedilir (ekranda düğme kapalıdır). Yönetici işlemi yapar. | Başarılı | |
| S12 | Öğrenci kartı 45 gün önce bulunmuş (süre 30 gün) | Önce "İmha", sonra kısa açıklamayla "Kuruma iade", en son uzun açıklamayla "Kuruma iade" denenir. | İlk ikisi reddedilir. Üçüncüsü kabul edilir. Ekranda kimlik belgesi için yalnızca "İlgili kuruma iade" seçeneği görünür. | Başarılı | |
| S13 | Boş liste | Telefonu eksik ilan, T.C. no'suz kimlik ilanı ve geçerli bir ilan kaydedilmek istenir. | İlk ikisi reddedilir. Üçüncüsü "Açık" olarak kaydedilir. | Başarılı | |
| S14 | Kayıptan 1 gün sonra bulunan cüzdan, kayıptan önce bulunan bir cüzdan ve bir kulaklık | "Kahverengi cüzdanım" ilanı kaydedilir. Adaylara bakılır ve eşleştirilir. İkinci bir cüzdan ilanı aynı eşyaya bağlanmak istenir. | Yalnızca kayıptan sonra bulunan cüzdan aday olur (100 puan). Eşleşme yapılır. İkinci ilanla eşleştirme reddedilir. | Başarılı | |
| S15 | İki kart ilanı: biri 12345678950, diğeri 34567890124 numaralı | Belgede 12345678950 yazan kart kaydedilir. Önerilen ilanla eşleştirilir. Ardından elden çıkarılmak istenir. | Kayıttan sonra yalnızca numarası tutan ilan önerilir, başkasının kartı önerilmez. Eşleşmiş kart elden çıkarılamaz. | Başarılı | |
| S16 | Uygulamanın örnek kayıtları | İstatistikler ekranı açılır. | 7 eşya, 5 bekleyen, 1 teslim, 1 elden çıkarma, sahibine ulaşma %50, süresi dolan 1, 3 açık ilan. | Başarılı | |
| S17 | "Cüzdn" adıyla kaydedilmiş bekleyen eşya | Adı "Cüzdan" olarak düzeltilir. Ad boşaltılmaya çalışılır. Eşya bir ilanla eşleştirilip kategorisi değiştirilmek istenir. Teslim edilmiş bir kart düzenlenmek istenir. | Düzeltme kaydedilir, kaydeden bilgisi korunur. Diğer üç işlem reddedilir. | Başarılı | |
| S18 | Açık ilan | Eşya adı ve telefon düzeltilir. İlan eşleştirildikten sonra tekrar düzenlenmek istenir. | İlk düzeltme kaydedilir. Eşleşmiş ilan düzenlenemez. | Başarılı | |
| S19 | Örnek hesaplar | "gorevli" yeni hesap açmayı dener. Yönetici alınmış, Türkçe karakterli, zayıf parolalı ve tekrarı tutmayan hesaplar dener. Sonra geçerli "Ali.Veli" hesabını açar. | Görevli reddedilir. Hatalı dört hesap reddedilir. "ali.veli" açılır ve giriş yapabilir. | Başarılı | |
| S20 | Örnek hesaplar | Yönetici kendini pasife almayı dener. "gorevli"yi pasife alır, sonra aktif eder. İkinci bir yönetici açılır, biri diğerini pasife alır. Son yönetici kendini kapatmayı dener. | Kendini kapatma reddedilir. Pasif hesap giriş yapamaz, aktif edilince yapabilir. Son yönetici kapatılamaz. | Başarılı | |
| S21 | "gorevli" girişi | Yanlış mevcut parolayla, eskisiyle aynı yeni parolayla ve geçerli yeni parolayla değiştirme denenir. | İlk ikisi reddedilir. Üçüncüsünden sonra yeni parola geçerli, eski parola geçersiz olur. | Başarılı | |
| S22 | Giriş yok (ziyaretçi) | Önce eşya adı boş, sonra dolu bir ilan bırakılır. | Boş ilan reddedilir. Dolu ilan `KI-0001` numarasıyla kaydedilir; görevli onu açık ilanlarda "Ziyaretçi" olarak görür. | Başarılı | |
| S23 | Giriş yok (ziyaretçi) | Aynı telefonla 4 ilan, başka telefonla 1 ilan bırakılır. | Dördüncü ilan reddedilir (K20). Başka telefonla ilan kabul edilir. | Başarılı | |
| S24 | Giriş yok (ziyaretçi) | İlan yanlış telefonla, olmayan numarayla, sonra doğru bilgilerle sorgulanır; arada benzer eşya kaydedilir, ilan eşleştirilir ve eşya teslim edilir. | İlk ikisi aynı mesajla reddedilir. Sırasıyla "henüz yok", "benzer kayıtlar var" (eşya ayrıntısı yok), "eşyanız bulundu, takip no KE-0001", "teslim edildi" yazar. | Başarılı | |
| S25 | Şifresiz ana ekran | Bir cüzdan (tarifinde "200 TL") ve bir termos kaydedilir, termos teslim edilir. Liste açılır; "cüzdan", "ke-0001" ve "200 TL" aranır. | Yalnızca cüzdan listelenir. Listede tarif, renk, seri no, kimlik no ve bulan kişi yoktur. Ad ve takip no ile bulunur; tarifteki "200 TL" ile bulunamaz. | Başarılı | |
