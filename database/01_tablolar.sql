-- Kayıp Eşya Takip | 01 - Tabloları oluştur (MySQL 8)
-- Önce 00_veritabani.sql ile kendi veritabanını oluşturup seç.
-- Türkçe karakterlerin doğru kaydedilmesi için bağlantının karakter setini ayarla.
SET NAMES utf8mb4;
-- Aşağıdaki sorgu kendi veritabanının adını göstermeli. NULL veya başka bir ad görürsen dur.
SELECT DATABASE() AS secili_sema;

-- İlişkiler:
--   kategori 1 ---- N esya              (bir kategoride birden çok eşya)
--   kategori 1 ---- N kayip_ilani       (bir kategoride birden çok ilan)
--   esya     1 ---- 0..1 teslim_kaydi   (bir eşya en fazla bir kez teslim edilir: esya_id UNIQUE)
--   esya     1 ---- 0..1 kayip_ilani    (bir eşya en fazla bir ilanla eşleşir: eslesen_esya_id UNIQUE)
--   gorevli  1 ---- N esya / teslim_kaydi / kayip_ilani  (işlemi kimin yaptığı)
--
-- Tabloları sıfırdan kurmak için yorumu kaldırıp önce bu beş satırı çalıştırabilirsin.
-- DİKKAT: Tablolardaki bütün kayıtları siler.
-- DROP TABLE IF EXISTS kayip_ilani;
-- DROP TABLE IF EXISTS teslim_kaydi;
-- DROP TABLE IF EXISTS esya;
-- DROP TABLE IF EXISTS gorevli;
-- DROP TABLE IF EXISTS kategori;

CREATE TABLE IF NOT EXISTS kategori (
    id           INT          NOT NULL AUTO_INCREMENT,
    kod          VARCHAR(20)  NOT NULL,   -- GENEL / ELEKTRONIK / KIMLIK: C# tarafında alt sınıfı seçer
    ad           VARCHAR(50)  NOT NULL,
    saklama_gunu INT          NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_kategori_kod UNIQUE (kod),
    CONSTRAINT ck_kategori_saklama CHECK (saklama_gunu > 0)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS gorevli (
    id            INT          NOT NULL AUTO_INCREMENT,
    kullanici_adi VARCHAR(30)  NOT NULL,
    ad_soyad      VARCHAR(100) NOT NULL,
    rol           TINYINT      NOT NULL DEFAULT 1,   -- 1 Görevli, 2 Yönetici
    parola_ozeti  BINARY(32)   NOT NULL,             -- PBKDF2-SHA256, 100.000 tekrar. Parolanın kendisi tutulmaz.
    tuz           BINARY(16)   NOT NULL,
    aktif         TINYINT(1)   NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT uq_gorevli_kullanici UNIQUE (kullanici_adi),
    CONSTRAINT ck_gorevli_rol CHECK (rol IN (1, 2))
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS esya (
    id                       INT           NOT NULL AUTO_INCREMENT,
    kategori_id              INT           NOT NULL,
    ad                       VARCHAR(100)  NOT NULL,
    aciklama                 VARCHAR(500)  NULL,
    renk                     VARCHAR(30)   NULL,
    bulundugu_yer            VARCHAR(100)  NOT NULL,
    bulan_kisi               VARCHAR(100)  NULL,
    bulunma_tarihi           DATE          NOT NULL,
    seri_no                  VARCHAR(50)   NULL,
    belge_kimlik_no          CHAR(11)      NULL,
    durum                    TINYINT       NOT NULL DEFAULT 1,   -- 1 Bekliyor, 2 Teslim edildi, 3 Elden çıkarıldı
    kaydeden_gorevli_id      INT           NULL,
    elden_cikarma_tarihi     DATE          NULL,
    elden_cikarma_turu       TINYINT       NULL,                 -- 1 Bağış, 2 İmha, 3 Kuruma iade
    elden_cikarma_aciklamasi VARCHAR(200)  NULL,
    elden_cikaran_gorevli_id INT           NULL,
    kayit_zamani             DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_esya_kategori FOREIGN KEY (kategori_id) REFERENCES kategori (id),
    CONSTRAINT fk_esya_kaydeden FOREIGN KEY (kaydeden_gorevli_id) REFERENCES gorevli (id),
    CONSTRAINT fk_esya_cikaran FOREIGN KEY (elden_cikaran_gorevli_id) REFERENCES gorevli (id),
    CONSTRAINT ck_esya_durum CHECK (durum IN (1, 2, 3)),
    CONSTRAINT ck_esya_cikarma_turu CHECK (elden_cikarma_turu IS NULL OR elden_cikarma_turu IN (1, 2, 3)),
    -- Elden çıkarılan eşyanın tarihi ve türü olmalı, diğerlerinin olmamalı.
    CONSTRAINT ck_esya_elden_cikarma CHECK (
        (durum = 3 AND elden_cikarma_tarihi IS NOT NULL AND elden_cikarma_turu IS NOT NULL)
     OR (durum <> 3 AND elden_cikarma_tarihi IS NULL AND elden_cikarma_turu IS NULL)),
    INDEX ix_esya_durum (durum, bulunma_tarihi)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS teslim_kaydi (
    id                     INT           NOT NULL AUTO_INCREMENT,
    esya_id                INT           NOT NULL,
    ad_soyad               VARCHAR(100)  NOT NULL,
    kimlik_no              CHAR(11)      NOT NULL,
    telefon                VARCHAR(20)   NOT NULL,
    teslim_tarihi          DATETIME      NOT NULL,
    teslim_eden_gorevli_id INT           NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_teslim_esya FOREIGN KEY (esya_id) REFERENCES esya (id),
    CONSTRAINT fk_teslim_gorevli FOREIGN KEY (teslim_eden_gorevli_id) REFERENCES gorevli (id),
    -- İş kuralı K3 veri tabanında da korunur: bir eşyanın ikinci teslim kaydı eklenemez (hata 1062).
    CONSTRAINT uq_teslim_esya UNIQUE (esya_id)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS kayip_ilani (
    id                  INT           NOT NULL AUTO_INCREMENT,
    kategori_id         INT           NOT NULL,
    esya_adi            VARCHAR(100)  NOT NULL,
    aciklama            VARCHAR(500)  NULL,
    renk                VARCHAR(30)   NULL,
    kaybettigi_yer      VARCHAR(100)  NULL,
    kayip_tarihi        DATE          NOT NULL,
    sahip_ad_soyad      VARCHAR(100)  NOT NULL,
    sahip_telefon       VARCHAR(20)   NOT NULL,
    sahip_kimlik_no     CHAR(11)      NULL,
    durum               TINYINT       NOT NULL DEFAULT 1,   -- 1 Açık, 2 Eşleşti, 3 Kapandı
    eslesen_esya_id     INT           NULL,
    eslesme_zamani      DATETIME      NULL,
    kaydeden_gorevli_id INT           NULL,
    olusturma_zamani    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    CONSTRAINT fk_ilan_kategori FOREIGN KEY (kategori_id) REFERENCES kategori (id),
    CONSTRAINT fk_ilan_esya FOREIGN KEY (eslesen_esya_id) REFERENCES esya (id),
    CONSTRAINT fk_ilan_gorevli FOREIGN KEY (kaydeden_gorevli_id) REFERENCES gorevli (id),
    -- İş kuralı K10 veri tabanında da korunur: bir eşya en fazla bir ilanla eşleşir (hata 1062).
    CONSTRAINT uq_ilan_eslesen_esya UNIQUE (eslesen_esya_id),
    CONSTRAINT ck_ilan_durum CHECK (durum IN (1, 2, 3)),
    CONSTRAINT ck_ilan_eslesme CHECK ((durum = 2 AND eslesen_esya_id IS NOT NULL)
                                   OR (durum <> 2 AND eslesen_esya_id IS NULL)),
    INDEX ix_ilan_durum (durum, kayip_tarihi)
) ENGINE=InnoDB DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;

SHOW TABLES;
