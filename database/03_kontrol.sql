-- Kayıp Eşya Takip | 03 - Senaryo kontrolleri (salt okunur)
-- Uygulamada bir işlem yaptıktan veya bir işlem reddedildikten sonra veri tabanındaki durumu doğrula.
SET NAMES utf8mb4;
SELECT DATABASE() AS secili_sema;

-- Bütün eşyalar, durumları, kaydeden görevli ve varsa teslim / elden çıkarma bilgisi
SELECT e.id, CONCAT('KE-', LPAD(e.id, 4, '0')) AS takip_no, k.ad AS kategori, e.ad,
       CASE e.durum WHEN 1 THEN 'Bekliyor' WHEN 2 THEN 'Teslim edildi' ELSE 'Elden çıkarıldı' END AS durum,
       e.bulunma_tarihi, DATE_ADD(e.bulunma_tarihi, INTERVAL k.saklama_gunu DAY) AS saklama_sonu,
       kg.ad_soyad AS kaydeden,
       t.ad_soyad AS teslim_alan, tg.ad_soyad AS teslim_eden,
       CASE e.elden_cikarma_turu WHEN 1 THEN 'Bağış' WHEN 2 THEN 'İmha' WHEN 3 THEN 'Kuruma iade' END AS cikarma_turu,
       cg.ad_soyad AS cikaran
FROM esya e
INNER JOIN kategori k ON k.id = e.kategori_id
LEFT JOIN teslim_kaydi t ON t.esya_id = e.id
LEFT JOIN gorevli kg ON kg.id = e.kaydeden_gorevli_id
LEFT JOIN gorevli tg ON tg.id = t.teslim_eden_gorevli_id
LEFT JOIN gorevli cg ON cg.id = e.elden_cikaran_gorevli_id
ORDER BY e.id;

-- Kayıp ilanları ve eşleştikleri eşya
SELECT i.id, CONCAT('KI-', LPAD(i.id, 4, '0')) AS ilan_no, k.ad AS kategori, i.esya_adi, i.sahip_ad_soyad,
       CASE i.durum WHEN 1 THEN 'Açık' WHEN 2 THEN 'Eşleşti' ELSE 'Kapandı' END AS durum,
       CONCAT('KE-', LPAD(i.eslesen_esya_id, 4, '0')) AS eslesen_esya
FROM kayip_ilani i
INNER JOIN kategori k ON k.id = i.kategori_id
ORDER BY i.id;

-- S5: Bir eşyanın en fazla 1 teslim kaydı olmalı. Bu sorgu boş dönmeli.
SELECT esya_id, COUNT(*) AS teslim_sayisi
FROM teslim_kaydi
GROUP BY esya_id
HAVING COUNT(*) > 1;

-- Durumu 'Teslim edildi' olup teslim kaydı olmayan (veya tersi) eşya olmamalı. Bu sorgu boş dönmeli.
SELECT e.id, e.durum, t.id AS teslim_id
FROM esya e
LEFT JOIN teslim_kaydi t ON t.esya_id = e.id
WHERE (e.durum = 2 AND t.id IS NULL) OR (e.durum <> 2 AND t.id IS NOT NULL);

-- S8: Saklama süresi dolmuş ve hâlâ bekleyen eşyalar
SELECT e.id, e.ad, e.bulunma_tarihi, k.saklama_gunu
FROM esya e
INNER JOIN kategori k ON k.id = e.kategori_id
WHERE e.durum = 1 AND CURDATE() > DATE_ADD(e.bulunma_tarihi, INTERVAL k.saklama_gunu DAY);

-- K9: Kimlik belgesi yalnızca kuruma iade edilebilir. Bu sorgu boş dönmeli.
SELECT e.id, e.ad, e.elden_cikarma_turu
FROM esya e
INNER JOIN kategori k ON k.id = e.kategori_id
WHERE k.kod = 'KIMLIK' AND e.durum = 3 AND e.elden_cikarma_turu <> 3;
