-- Kayıp Eşya Takip | 00 - Bölüm MySQL sunucusunda proje veritabanını seç
-- MySQL Workbench'te bölüm sunucusuna kişisel kullanıcı adın (öğrenci numaran) ve parolanla bağlan.
-- Fakülte dışındaysan önce üniversite VPN'ini aç. Parolanı bu dosyaya yazma.
--
-- Sunucuda her öğrenciye hazır bir veritabanı açılmıştır: db_<ogrenci_no>.
-- Öğrenci hesabının yeni veritabanı oluşturma yetkisi yoktur (CREATE DATABASE -> Error 1044),
-- bu yüzden proje tabloları bu hazır veritabanına kurulur.
--
-- 1. Aşağıdaki satırda OGRENCINO yerine öğrenci numaranı yaz, sonra iki satırı çalıştır.
SET NAMES utf8mb4;
USE db_OGRENCINO;   -- OGRENCINO yerine kendi öğrenci numaranı yaz

-- 2. Sonuç kendi veritabanının adı olmalı. Uygulamanın bağlantı ekranına da bu adı yazacaksın.
--    Ardından aynı bağlantıda 01_tablolar.sql, 02_ornek_veri.sql ve 03_kontrol.sql dosyalarını sırayla çalıştır.
SELECT DATABASE() AS secili_sema;
