using KayipEsya.Entities;
using MySqlConnector;
using static KayipEsya.DAL.OkuyucuUzantilari;

namespace KayipEsya.DAL;

/// <summary>
/// Bölüm sunucusundaki MySQL veri tabanıyla çalışan eşya deposu.
/// Kullanıcının girdiği her değer SQL komutuna @parametre olarak verilir; metne birleştirilmez.
/// Tablolar: database/01_tablolar.sql
/// </summary>
public sealed class MySqlEsyaDeposu : IEsyaDeposu
{
    /// <summary>MySQL'in UNIQUE kısıtı ihlalinde verdiği hata kodu.</summary>
    internal const int MukerrerKayitHatasi = 1062;

    private readonly MySqlBaglantisi _baglanti;

    public MySqlEsyaDeposu(MySqlBaglantisi baglanti)
    {
        _baglanti = baglanti;
    }

    public IReadOnlyList<EsyaKategorisi> KategorileriListele()
    {
        using var baglanti = _baglanti.Ac();
        const string sql = "SELECT id, kod, ad, saklama_gunu FROM kategori ORDER BY id;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var o = komut.ExecuteReader();

        var liste = new List<EsyaKategorisi>();
        while (o.Read())
            liste.Add(KategoriFabrikasi.Olustur(o.Sayi("id"), o.Metin("kod"), o.Metin("ad"), o.Sayi("saklama_gunu")));
        return liste;
    }

    public int Ekle(BulunanEsya esya)
    {
        using var baglanti = _baglanti.Ac();
        const string sql = @"
INSERT INTO esya (kategori_id, ad, aciklama, renk, bulundugu_yer, bulan_kisi, bulunma_tarihi,
                  seri_no, belge_kimlik_no, durum, kaydeden_gorevli_id)
VALUES (@kategoriId, @ad, @aciklama, @renk, @yer, @bulan, @tarih,
        @seriNo, @belgeKimlikNo, @durum, @gorevliId);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@kategoriId", esya.Kategori.Id);
        komut.Parameters.AddWithValue("@ad", esya.Ad);
        komut.Parameters.AddWithValue("@aciklama", esya.Aciklama);
        komut.Parameters.AddWithValue("@renk", esya.Renk);
        komut.Parameters.AddWithValue("@yer", esya.BulunduguYer);
        komut.Parameters.AddWithValue("@bulan", esya.BulanKisi);
        komut.Parameters.AddWithValue("@tarih", esya.BulunmaTarihi.Date);
        komut.Parameters.AddWithValue("@seriNo", DegerVeyaNull(esya.SeriNo));
        komut.Parameters.AddWithValue("@belgeKimlikNo", DegerVeyaNull(esya.BelgeKimlikNo));
        komut.Parameters.AddWithValue("@durum", (int)esya.Durum);
        komut.Parameters.AddWithValue("@gorevliId", DegerVeyaNull(esya.KaydedenGorevliId));
        komut.ExecuteNonQuery();

        esya.Id = (int)komut.LastInsertedId;
        return esya.Id;
    }

    public BulunanEsya? Getir(int id) => Listele(new EsyaFiltresi { Id = id }).FirstOrDefault();

    public IReadOnlyList<BulunanEsya> Listele(EsyaFiltresi filtre)
    {
        using var baglanti = _baglanti.Ac();
        const string sql = @"
SELECT e.id, e.ad, e.aciklama, e.renk, e.bulundugu_yer, e.bulan_kisi, e.bulunma_tarihi,
       e.seri_no, e.belge_kimlik_no, e.durum, e.kaydeden_gorevli_id, kg.ad_soyad AS kaydeden_adi,
       e.elden_cikarma_tarihi, e.elden_cikarma_turu, e.elden_cikarma_aciklamasi,
       e.elden_cikaran_gorevli_id, cg.ad_soyad AS cikaran_adi,
       k.id AS kategori_id, k.kod, k.ad AS kategori_ad, k.saklama_gunu,
       t.id AS teslim_id, t.ad_soyad, t.kimlik_no, t.telefon, t.teslim_tarihi,
       t.teslim_eden_gorevli_id, tg.ad_soyad AS teslim_eden_adi
FROM esya e
INNER JOIN kategori k ON k.id = e.kategori_id
LEFT JOIN teslim_kaydi t ON t.esya_id = e.id
LEFT JOIN gorevli kg ON kg.id = e.kaydeden_gorevli_id
LEFT JOIN gorevli cg ON cg.id = e.elden_cikaran_gorevli_id
LEFT JOIN gorevli tg ON tg.id = t.teslim_eden_gorevli_id
WHERE (@id IS NULL OR e.id = @id)
  AND (@kategoriId IS NULL OR e.kategori_id = @kategoriId)
  AND (@durum IS NULL OR e.durum = @durum)
  AND (@metin IS NULL OR e.ad LIKE @metin OR e.aciklama LIKE @metin
       OR e.renk LIKE @metin OR e.bulundugu_yer LIKE @metin)
ORDER BY e.bulunma_tarihi DESC, e.id DESC;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@id", DegerVeyaNull(filtre.Id));
        komut.Parameters.AddWithValue("@kategoriId", DegerVeyaNull(filtre.KategoriId));
        komut.Parameters.AddWithValue("@durum", filtre.Durum.HasValue ? (int)filtre.Durum.Value : DBNull.Value);
        komut.Parameters.AddWithValue("@metin",
            string.IsNullOrWhiteSpace(filtre.Metin) ? DBNull.Value : "%" + filtre.Metin.Trim() + "%");

        var kategoriler = new Dictionary<int, EsyaKategorisi>();
        var liste = new List<BulunanEsya>();
        using var o = komut.ExecuteReader();
        while (o.Read())
        {
            int katId = o.Sayi("kategori_id");
            if (!kategoriler.TryGetValue(katId, out var kategori))
            {
                kategori = KategoriFabrikasi.Olustur(katId, o.Metin("kod"), o.Metin("kategori_ad"), o.Sayi("saklama_gunu"));
                kategoriler[katId] = kategori;
            }

            var esya = new BulunanEsya(kategori)
            {
                Id = o.Sayi("id"),
                Ad = o.Metin("ad"),
                Aciklama = o.MetinVeyaNull("aciklama") ?? "",
                Renk = o.MetinVeyaNull("renk") ?? "",
                BulunduguYer = o.Metin("bulundugu_yer"),
                BulanKisi = o.MetinVeyaNull("bulan_kisi") ?? "",
                BulunmaTarihi = o.Tarih("bulunma_tarihi"),
                SeriNo = o.MetinVeyaNull("seri_no"),
                BelgeKimlikNo = o.MetinVeyaNull("belge_kimlik_no"),
                KaydedenGorevliId = o.SayiVeyaNull("kaydeden_gorevli_id"),
                KaydedenGorevliAdi = o.MetinVeyaNull("kaydeden_adi")
            };

            TeslimKaydi? teslim = null;
            var teslimId = o.SayiVeyaNull("teslim_id");
            if (teslimId.HasValue)
            {
                teslim = new TeslimKaydi(esya.Id, o.Metin("ad_soyad"), o.Metin("kimlik_no"), o.Metin("telefon"),
                    o.Tarih("teslim_tarihi"), o.SayiVeyaNull("teslim_eden_gorevli_id"), o.MetinVeyaNull("teslim_eden_adi"))
                { Id = teslimId.Value };
            }

            EldenCikarmaKaydi? cikarma = null;
            var cikarmaTarihi = o.TarihVeyaNull("elden_cikarma_tarihi");
            if (cikarmaTarihi.HasValue)
            {
                cikarma = new EldenCikarmaKaydi(cikarmaTarihi.Value,
                    (EldenCikarmaTuru)(o.SayiVeyaNull("elden_cikarma_turu") ?? (int)EldenCikarmaTuru.Imha),
                    o.MetinVeyaNull("elden_cikarma_aciklamasi") ?? "",
                    o.SayiVeyaNull("elden_cikaran_gorevli_id"), o.MetinVeyaNull("cikaran_adi"));
            }

            esya.DurumuGeriYukle((EsyaDurumu)o.Sayi("durum"), teslim, cikarma);
            liste.Add(esya);
        }
        return liste;
    }

    public void Guncelle(BulunanEsya esya)
    {
        using var baglanti = _baglanti.Ac();
        const string sql = @"
UPDATE esya
SET kategori_id = @kategoriId, ad = @ad, aciklama = @aciklama, renk = @renk, bulundugu_yer = @yer,
    bulan_kisi = @bulan, bulunma_tarihi = @tarih, seri_no = @seriNo, belge_kimlik_no = @belgeKimlikNo
WHERE id = @id AND durum = @beklenen;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@kategoriId", esya.Kategori.Id);
        komut.Parameters.AddWithValue("@ad", esya.Ad);
        komut.Parameters.AddWithValue("@aciklama", esya.Aciklama);
        komut.Parameters.AddWithValue("@renk", esya.Renk);
        komut.Parameters.AddWithValue("@yer", esya.BulunduguYer);
        komut.Parameters.AddWithValue("@bulan", esya.BulanKisi);
        komut.Parameters.AddWithValue("@tarih", esya.BulunmaTarihi.Date);
        komut.Parameters.AddWithValue("@seriNo", DegerVeyaNull(esya.SeriNo));
        komut.Parameters.AddWithValue("@belgeKimlikNo", DegerVeyaNull(esya.BelgeKimlikNo));
        komut.Parameters.AddWithValue("@id", esya.Id);
        komut.Parameters.AddWithValue("@beklenen", (int)EsyaDurumu.Bekliyor);
        if (komut.ExecuteNonQuery() != 1)
            throw new EsZamanlilikHatasi($"{esya.TakipNo} artık beklemede değil. Değişiklik kaydedilmedi.");
    }

    public void TeslimKaydet(BulunanEsya esya)
    {
        var t = esya.Teslim ?? throw new ArgumentException("Teslim bilgisi olmayan eşya kaydedilemez.");

        using var baglanti = _baglanti.Ac();
        using var islem = baglanti.BeginTransaction();
        try
        {
            // Mevcut durumu koşul olarak kullan: eşya bu arada teslim edildiyse 0 satır değişir.
            using (var guncelle = new MySqlCommand(
                "UPDATE esya SET durum = @yeni WHERE id = @id AND durum = @beklenen;", baglanti, islem))
            {
                guncelle.Parameters.AddWithValue("@yeni", (int)EsyaDurumu.TeslimEdildi);
                guncelle.Parameters.AddWithValue("@id", esya.Id);
                guncelle.Parameters.AddWithValue("@beklenen", (int)EsyaDurumu.Bekliyor);
                if (guncelle.ExecuteNonQuery() != 1)
                    throw new EsZamanlilikHatasi($"{esya.TakipNo} artık beklemede değil. Teslim kaydedilmedi.");
            }

            using (var ekle = new MySqlCommand(@"
INSERT INTO teslim_kaydi (esya_id, ad_soyad, kimlik_no, telefon, teslim_tarihi, teslim_eden_gorevli_id)
VALUES (@esyaId, @adSoyad, @kimlikNo, @telefon, @tarih, @gorevliId);", baglanti, islem))
            {
                ekle.Parameters.AddWithValue("@esyaId", esya.Id);
                ekle.Parameters.AddWithValue("@adSoyad", t.AdSoyad);
                ekle.Parameters.AddWithValue("@kimlikNo", t.KimlikNo);
                ekle.Parameters.AddWithValue("@telefon", t.Telefon);
                ekle.Parameters.AddWithValue("@tarih", t.TeslimTarihi);
                ekle.Parameters.AddWithValue("@gorevliId", DegerVeyaNull(t.TeslimEdenGorevliId));
                ekle.ExecuteNonQuery();
                t.Id = (int)ekle.LastInsertedId;
            }

            islem.Commit();
        }
        catch (MySqlException ex) when (ex.Number == MukerrerKayitHatasi)
        {
            // teslim_kaydi.esya_id UNIQUE: aynı eşyaya ikinci teslim kaydı veri tabanında da engellenir.
            islem.Rollback();
            throw new EsZamanlilikHatasi($"{esya.TakipNo} için zaten bir teslim kaydı var. Teslim kaydedilmedi.");
        }
        catch
        {
            islem.Rollback();
            throw;
        }
    }

    public void EldenCikarmaKaydet(BulunanEsya esya)
    {
        var c = esya.EldenCikarma ?? throw new ArgumentException("Elden çıkarma bilgisi olmayan eşya kaydedilemez.");

        using var baglanti = _baglanti.Ac();
        const string sql = @"
UPDATE esya
SET durum = @yeni, elden_cikarma_tarihi = @tarih, elden_cikarma_turu = @tur,
    elden_cikarma_aciklamasi = @aciklama, elden_cikaran_gorevli_id = @gorevliId
WHERE id = @id AND durum = @beklenen;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@yeni", (int)EsyaDurumu.EldenCikarildi);
        komut.Parameters.AddWithValue("@tarih", c.Tarih);
        komut.Parameters.AddWithValue("@tur", (int)c.Tur);
        komut.Parameters.AddWithValue("@aciklama", c.Aciklama);
        komut.Parameters.AddWithValue("@gorevliId", DegerVeyaNull(c.GorevliId));
        komut.Parameters.AddWithValue("@id", esya.Id);
        komut.Parameters.AddWithValue("@beklenen", (int)EsyaDurumu.Bekliyor);
        if (komut.ExecuteNonQuery() != 1)
            throw new EsZamanlilikHatasi($"{esya.TakipNo} artık beklemede değil. İşlem kaydedilmedi.");
    }
}
