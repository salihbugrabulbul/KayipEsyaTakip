using KayipEsya.Entities;
using MySqlConnector;
using static KayipEsya.DAL.OkuyucuUzantilari;

namespace KayipEsya.DAL;

/// <summary>kayip_ilani tablosuyla çalışan depo.</summary>
public sealed class MySqlIlanDeposu : IIlanDeposu
{
    private readonly MySqlBaglantisi _baglanti;

    public MySqlIlanDeposu(MySqlBaglantisi baglanti)
    {
        _baglanti = baglanti;
    }

    private const string SecimSql = @"
SELECT i.id, i.esya_adi, i.aciklama, i.renk, i.kaybettigi_yer, i.kayip_tarihi,
       i.sahip_ad_soyad, i.sahip_telefon, i.sahip_kimlik_no, i.durum,
       i.eslesen_esya_id, i.eslesme_zamani, i.kaydeden_gorevli_id, i.olusturma_zamani,
       k.id AS kategori_id, k.kod, k.ad AS kategori_ad, k.saklama_gunu
FROM kayip_ilani i
INNER JOIN kategori k ON k.id = i.kategori_id";

    public int Ekle(KayipIlani ilan)
    {
        using var baglanti = _baglanti.Ac();
        const string sql = @"
INSERT INTO kayip_ilani (kategori_id, esya_adi, aciklama, renk, kaybettigi_yer, kayip_tarihi,
                         sahip_ad_soyad, sahip_telefon, sahip_kimlik_no, durum, kaydeden_gorevli_id, olusturma_zamani)
VALUES (@kategoriId, @esyaAdi, @aciklama, @renk, @yer, @tarih,
        @sahip, @telefon, @kimlikNo, @durum, @gorevliId, @olusturma);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@kategoriId", ilan.Kategori.Id);
        komut.Parameters.AddWithValue("@esyaAdi", ilan.EsyaAdi);
        komut.Parameters.AddWithValue("@aciklama", ilan.Aciklama);
        komut.Parameters.AddWithValue("@renk", ilan.Renk);
        komut.Parameters.AddWithValue("@yer", ilan.KaybettigiYer);
        komut.Parameters.AddWithValue("@tarih", ilan.KayipTarihi.Date);
        komut.Parameters.AddWithValue("@sahip", ilan.SahipAdSoyad);
        komut.Parameters.AddWithValue("@telefon", ilan.SahipTelefon);
        komut.Parameters.AddWithValue("@kimlikNo", DegerVeyaNull(ilan.SahipKimlikNo));
        komut.Parameters.AddWithValue("@durum", (int)ilan.Durum);
        komut.Parameters.AddWithValue("@gorevliId", DegerVeyaNull(ilan.KaydedenGorevliId));
        komut.Parameters.AddWithValue("@olusturma", ilan.OlusturmaZamani);
        komut.ExecuteNonQuery();

        ilan.Id = (int)komut.LastInsertedId;
        return ilan.Id;
    }

    public KayipIlani? Getir(int id) => Sorgula(SecimSql + " WHERE i.id = @id;", ("@id", id)).FirstOrDefault();

    public IReadOnlyList<KayipIlani> Listele(IlanDurumu? durum) =>
        Sorgula(SecimSql + " WHERE (@durum IS NULL OR i.durum = @durum) ORDER BY i.olusturma_zamani DESC, i.id DESC;",
            ("@durum", durum.HasValue ? (int)durum.Value : DBNull.Value));

    public void Guncelle(KayipIlani ilan)
    {
        using var baglanti = _baglanti.Ac();
        const string sql = @"
UPDATE kayip_ilani
SET kategori_id = @kategoriId, esya_adi = @esyaAdi, aciklama = @aciklama, renk = @renk, kaybettigi_yer = @yer,
    kayip_tarihi = @tarih, sahip_ad_soyad = @sahip, sahip_telefon = @telefon, sahip_kimlik_no = @kimlikNo
WHERE id = @id AND durum = @beklenen;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@kategoriId", ilan.Kategori.Id);
        komut.Parameters.AddWithValue("@esyaAdi", ilan.EsyaAdi);
        komut.Parameters.AddWithValue("@aciklama", ilan.Aciklama);
        komut.Parameters.AddWithValue("@renk", ilan.Renk);
        komut.Parameters.AddWithValue("@yer", ilan.KaybettigiYer);
        komut.Parameters.AddWithValue("@tarih", ilan.KayipTarihi.Date);
        komut.Parameters.AddWithValue("@sahip", ilan.SahipAdSoyad);
        komut.Parameters.AddWithValue("@telefon", ilan.SahipTelefon);
        komut.Parameters.AddWithValue("@kimlikNo", DegerVeyaNull(ilan.SahipKimlikNo));
        komut.Parameters.AddWithValue("@id", ilan.Id);
        komut.Parameters.AddWithValue("@beklenen", (int)IlanDurumu.Acik);
        if (komut.ExecuteNonQuery() != 1)
            throw new EsZamanlilikHatasi($"{ilan.IlanNo} artık açık değil. Değişiklik kaydedilmedi.");
    }

    public KayipIlani? EsyayaBagliIlan(int esyaId) =>
        Sorgula(SecimSql + " WHERE i.eslesen_esya_id = @esyaId;", ("@esyaId", esyaId)).FirstOrDefault();

    public void EslesmeKaydet(KayipIlani ilan)
    {
        using var baglanti = _baglanti.Ac();
        const string sql = @"
UPDATE kayip_ilani
SET durum = @yeni, eslesen_esya_id = @esyaId, eslesme_zamani = @zaman
WHERE id = @id AND durum = @beklenen;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@yeni", (int)IlanDurumu.Eslesti);
        komut.Parameters.AddWithValue("@esyaId", DegerVeyaNull(ilan.EslesenEsyaId));
        komut.Parameters.AddWithValue("@zaman", DegerVeyaNull(ilan.EslesmeZamani));
        komut.Parameters.AddWithValue("@id", ilan.Id);
        komut.Parameters.AddWithValue("@beklenen", (int)IlanDurumu.Acik);
        try
        {
            if (komut.ExecuteNonQuery() != 1)
                throw new EsZamanlilikHatasi($"{ilan.IlanNo} artık açık değil. Eşleştirme kaydedilmedi.");
        }
        catch (MySqlException ex) when (ex.Number == MySqlEsyaDeposu.MukerrerKayitHatasi)
        {
            // kayip_ilani.eslesen_esya_id UNIQUE: bir eşya en fazla bir ilana bağlanır.
            throw new EsZamanlilikHatasi("Bu eşya başka bir ilanla eşleştirilmiş. Eşleştirme kaydedilmedi.");
        }
    }

    public void KapatmaKaydet(KayipIlani ilan)
    {
        using var baglanti = _baglanti.Ac();
        using var komut = new MySqlCommand(
            "UPDATE kayip_ilani SET durum = @yeni WHERE id = @id AND durum = @beklenen;", baglanti);
        komut.Parameters.AddWithValue("@yeni", (int)IlanDurumu.Kapandi);
        komut.Parameters.AddWithValue("@id", ilan.Id);
        komut.Parameters.AddWithValue("@beklenen", (int)IlanDurumu.Acik);
        if (komut.ExecuteNonQuery() != 1)
            throw new EsZamanlilikHatasi($"{ilan.IlanNo} artık açık değil.");
    }

    private List<KayipIlani> Sorgula(string sql, params (string Ad, object Deger)[] parametreler)
    {
        using var baglanti = _baglanti.Ac();
        using var komut = new MySqlCommand(sql, baglanti);
        foreach (var (ad, deger) in parametreler)
            komut.Parameters.AddWithValue(ad, deger);

        var kategoriler = new Dictionary<int, EsyaKategorisi>();
        var liste = new List<KayipIlani>();
        using var o = komut.ExecuteReader();
        while (o.Read())
        {
            int katId = o.Sayi("kategori_id");
            if (!kategoriler.TryGetValue(katId, out var kategori))
            {
                kategori = KategoriFabrikasi.Olustur(katId, o.Metin("kod"), o.Metin("kategori_ad"), o.Sayi("saklama_gunu"));
                kategoriler[katId] = kategori;
            }

            var ilan = new KayipIlani(kategori)
            {
                Id = o.Sayi("id"),
                EsyaAdi = o.Metin("esya_adi"),
                Aciklama = o.MetinVeyaNull("aciklama") ?? "",
                Renk = o.MetinVeyaNull("renk") ?? "",
                KaybettigiYer = o.MetinVeyaNull("kaybettigi_yer") ?? "",
                KayipTarihi = o.Tarih("kayip_tarihi"),
                SahipAdSoyad = o.Metin("sahip_ad_soyad"),
                SahipTelefon = o.Metin("sahip_telefon"),
                SahipKimlikNo = o.MetinVeyaNull("sahip_kimlik_no"),
                KaydedenGorevliId = o.SayiVeyaNull("kaydeden_gorevli_id"),
                OlusturmaZamani = o.Tarih("olusturma_zamani")
            };
            ilan.DurumuGeriYukle((IlanDurumu)o.Sayi("durum"), o.SayiVeyaNull("eslesen_esya_id"), o.TarihVeyaNull("eslesme_zamani"));
            liste.Add(ilan);
        }
        return liste;
    }
}
