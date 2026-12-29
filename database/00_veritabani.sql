-- Kayıp Eşya Takip | 00 - Bölüm MySQL sunucusunda kendi veritabanını oluştur
-- MySQL Workbench'te bölüm sunucusuna kişisel kullanıcı adın ve parolanla bağlan.
-- İlk bağlantıda Default Schema boş kalsın. Parolanı bu dosyaya yazma.
--
-- 1. Aşağıdaki İKİ satırda da 20261234 yerine kendi öğrenci numaranı yaz.
--    Sunucunun zorunlu bir ad kuralı varsa ona uygun adı kullan.
--    Dosyanın tamamını birden çalıştırma: önce yalnız CREATE satırını seçip çalıştır.
CREATE DATABASE `kayipesya_20261234`
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

-- 2. CREATE başarılıysa USE satırını çalıştır.
SET NAMES utf8mb4;
USE `kayipesya_20261234`;

-- 3. Sonuç kendi veritabanının adı olmalı. Uygulamanın bağlantı ekranına da bu adı yazacaksın.
--    Ardından aynı bağlantıda 01_tablolar.sql dosyasını aç.
SELECT DATABASE() AS secili_sema;
