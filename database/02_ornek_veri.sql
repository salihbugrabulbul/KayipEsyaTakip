-- Kayıp Eşya Takip | 02 - Örnek veri (MySQL 8)
-- 01_tablolar.sql'den sonra, aynı veritabanında çalıştır. İlk sorgu kendi veritabanın olmalı.
SET NAMES utf8mb4;
SELECT DATABASE() AS secili_sema;

-- Tarihler bugüne göre hesaplanır; böylece saklama süresi senaryoları her gün denenebilir.
-- Kişi bilgileri kurgusaldır. Betik iki kez çalıştırılırsa kayıtlar çoğalmaz.

-- Kategoriler
INSERT INTO kategori (kod, ad, saklama_gunu)
SELECT aday.kod, aday.ad, aday.gun
FROM (
    SELECT 1 AS sira, 'GENEL' AS kod, 'Genel eşya' AS ad, 90 AS gun
    UNION ALL SELECT 2, 'ELEKTRONIK', 'Elektronik', 180
    UNION ALL SELECT 3, 'KIMLIK', 'Kimlik / kart', 30
) AS aday
LEFT JOIN kategori AS mevcut ON mevcut.kod = aday.kod
WHERE mevcut.id IS NULL
ORDER BY aday.sira;

-- Örnek görevli hesapları (uygulamanın "Örnek veriyle çalış" hesaplarıyla aynı):
--   yonetici / Yonetici123   (Yönetici: elden çıkarma yapabilir)
--   gorevli  / Gorevli123    (Görevli)
-- Parolalar tuzlu özet (PBKDF2-SHA256) olarak saklanır.
-- Projeyi sunduktan sonra bu örnek hesapları silin veya parolalarını değiştirin.
INSERT INTO gorevli (kullanici_adi, ad_soyad, rol, parola_ozeti, tuz, aktif)
SELECT aday.kadi, aday.ad, aday.rol, UNHEX(aday.ozet), UNHEX(aday.tuz), 1
FROM (
    SELECT 1 AS sira, 'yonetici' AS kadi, 'Selin Aydın' AS ad, 2 AS rol,
           '42EFE9B6EDB8E180A4DE47650D28A0A5CAC57D77CCF820E4F536BE2A7DDAB406' AS ozet,
           'E4CAC4043ED6ACA73284630912C55908' AS tuz
    UNION ALL SELECT 2, 'gorevli', 'Murat Çelik', 1,
           'AED5C6DB54460C825C0954F2770777E46A0F1403FE0B481175DCDB84F2DBF0DD',
           'B91A3F9C88899DEDF842970DCFA9E5E2'
) AS aday
LEFT JOIN gorevli AS mevcut ON mevcut.kullanici_adi = aday.kadi
WHERE mevcut.id IS NULL
ORDER BY aday.sira;

-- Örnek eşyalar yalnızca esya tablosu boşsa eklenir.
INSERT INTO esya (kategori_id, ad, aciklama, renk, bulundugu_yer, bulan_kisi, bulunma_tarihi,
                  seri_no, belge_kimlik_no, durum, kaydeden_gorevli_id,
                  elden_cikarma_tarihi, elden_cikarma_turu, elden_cikarma_aciklamasi, elden_cikaran_gorevli_id)
SELECT k.id, v.ad, v.aciklama, v.renk, v.yer, v.bulan, DATE_SUB(CURDATE(), INTERVAL v.gun_once DAY),
       v.seri_no, v.belge_kimlik_no, v.durum, g.id,
       CASE WHEN v.durum = 3 THEN DATE_SUB(CURDATE(), INTERVAL 100 DAY) END,
       CASE WHEN v.durum = 3 THEN 1 END,
       CASE WHEN v.durum = 3 THEN 'Kızılay giysi bağış kutusuna verildi.' END,
       CASE WHEN v.durum = 3 THEN y.id END
FROM (
    SELECT 1 AS sira, 'GENEL' AS kod, 'Cüzdan' AS ad, 'Deri cüzdan, içinde kütüphane kartı ve 50 TL var' AS aciklama,
           'Kahverengi' AS renk, 'Merkez kütüphane 2. kat' AS yer, 'Güvenlik - A. Yıldız' AS bulan, 3 AS gun_once,
           CAST(NULL AS CHAR(50)) AS seri_no, CAST(NULL AS CHAR(11)) AS belge_kimlik_no, 1 AS durum
    UNION ALL SELECT 2, 'ELEKTRONIK', 'Kablosuz kulaklık', 'Şarj kutusunda çizik var', 'Beyaz', 'Mühendislik amfi 3', 'Öğr. Gör. M. Kaya', 10, 'GX7K2LP9Q1', NULL, 1
    UNION ALL SELECT 3, 'KIMLIK', 'Öğrenci kimlik kartı', 'Fen Fakültesi öğrenci kartı', 'Mavi', 'Yemekhane girişi', 'Kantin görevlisi', 5, NULL, '12345678950', 1
    UNION ALL SELECT 4, 'GENEL', 'Şemsiye', 'Katlanır, sapı kırık', 'Siyah', 'Rektörlük önü', 'Bilinmiyor', 120, NULL, NULL, 1
    UNION ALL SELECT 5, 'GENEL', 'Sırt çantası', 'İçinde iki defter ve kalem kutusu', 'Lacivert', 'Spor salonu soyunma odası', 'Salon görevlisi', 1, NULL, NULL, 1
    UNION ALL SELECT 6, 'GENEL', 'Termos', 'Paslanmaz çelik, üzerinde çıkartma var', 'Yeşil', 'Kütüphane çalışma salonu', 'Güvenlik - A. Yıldız', 20, NULL, NULL, 2
    UNION ALL SELECT 7, 'GENEL', 'Atkı', 'Yün, çizgili', 'Kırmızı', 'Otobüs durağı', 'Bilinmiyor', 200, NULL, NULL, 3
) AS v
INNER JOIN kategori AS k ON k.kod = v.kod
LEFT JOIN gorevli AS g ON g.kullanici_adi = 'gorevli'
LEFT JOIN gorevli AS y ON y.kullanici_adi = 'yonetici'
WHERE NOT EXISTS (SELECT 1 FROM esya)
ORDER BY v.sira;

-- Termos (durum = 2) için teslim kaydı; zaten varsa eklenmez.
INSERT INTO teslim_kaydi (esya_id, ad_soyad, kimlik_no, telefon, teslim_tarihi, teslim_eden_gorevli_id)
SELECT e.id, 'Zeynep Arslan', '34567890124', '05321112233', DATE_SUB(NOW(), INTERVAL 18 DAY), g.id
FROM esya AS e
LEFT JOIN teslim_kaydi AS t ON t.esya_id = e.id
LEFT JOIN gorevli AS g ON g.kullanici_adi = 'gorevli'
WHERE e.ad = 'Termos' AND e.durum = 2 AND t.id IS NULL;

-- Örnek kayıp ilanları yalnızca kayip_ilani tablosu boşsa eklenir.
-- İlk ikisi örnek eşyalarla (cüzdan, öğrenci kartı) eşleşebilir; üçüncüsünün karşılığı yok.
INSERT INTO kayip_ilani (kategori_id, esya_adi, aciklama, renk, kaybettigi_yer, kayip_tarihi,
                         sahip_ad_soyad, sahip_telefon, sahip_kimlik_no, durum, kaydeden_gorevli_id, olusturma_zamani)
SELECT k.id, v.ad, v.aciklama, v.renk, v.yer, DATE_SUB(CURDATE(), INTERVAL v.gun_once DAY),
       v.sahip, v.tel, v.kimlik, 1, g.id, DATE_SUB(NOW(), INTERVAL v.gun_once - 1 DAY)
FROM (
    SELECT 1 AS sira, 'GENEL' AS kod, 'Kahverengi cüzdan' AS ad, 'Deri, içinde kütüphane kartım var' AS aciklama,
           'Kahverengi' AS renk, 'Kütüphane' AS yer, 4 AS gun_once, 'Ayşe Demir' AS sahip, '05321112233' AS tel,
           CAST(NULL AS CHAR(11)) AS kimlik
    UNION ALL SELECT 2, 'KIMLIK', 'Öğrenci kartı', 'Fen Fakültesi kartı', 'Mavi', 'Yemekhane', 6, 'Can Yılmaz', '05334445566', '12345678950'
    UNION ALL SELECT 3, 'ELEKTRONIK', 'Akıllı saat', 'Siyah kordonlu', 'Siyah', 'Spor salonu', 2, 'Deniz Koç', '05427778899', NULL
) AS v
INNER JOIN kategori AS k ON k.kod = v.kod
LEFT JOIN gorevli AS g ON g.kullanici_adi = 'gorevli'
WHERE NOT EXISTS (SELECT 1 FROM kayip_ilani)
ORDER BY v.sira;

SELECT e.id, k.ad AS kategori, e.ad, e.durum, e.bulunma_tarihi
FROM esya e INNER JOIN kategori k ON k.id = e.kategori_id
ORDER BY e.id;

SELECT id, kullanici_adi, ad_soyad, rol FROM gorevli ORDER BY id;
SELECT id, esya_adi, sahip_ad_soyad, durum FROM kayip_ilani ORDER BY id;
