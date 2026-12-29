using KayipEsya.Entities;
using MySqlConnector;

namespace KayipEsya.DAL;

/// <summary>gorevli tablosuyla çalışan depo. Parola yerine yalnızca özet ve tuz saklanır.</summary>
public sealed class MySqlGorevliDeposu : IGorevliDeposu
{
    private const string SecimSql = "SELECT id, kullanici_adi, ad_soyad, rol, parola_ozeti, tuz, aktif FROM gorevli";

    private readonly MySqlBaglantisi _baglanti;

    public MySqlGorevliDeposu(MySqlBaglantisi baglanti)
    {
        _baglanti = baglanti;
    }

    public GorevliHesabi? KullaniciAdiylaGetir(string kullaniciAdi) =>
        Sorgula(SecimSql + " WHERE kullanici_adi = @kadi;", ("@kadi", (kullaniciAdi ?? "").Trim())).FirstOrDefault();

    public GorevliHesabi? Getir(int id) => Sorgula(SecimSql + " WHERE id = @id;", ("@id", id)).FirstOrDefault();

    public IReadOnlyList<GorevliHesabi> Listele() => Sorgula(SecimSql + " ORDER BY ad_soyad;");

    public int Ekle(string kullaniciAdi, string adSoyad, GorevliRolu rol, byte[] parolaOzeti, byte[] tuz)
    {
        using var baglanti = _baglanti.Ac();
        const string sql = @"
INSERT INTO gorevli (kullanici_adi, ad_soyad, rol, parola_ozeti, tuz, aktif)
VALUES (@kadi, @ad, @rol, @ozet, @tuz, 1);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@kadi", kullaniciAdi);
        komut.Parameters.AddWithValue("@ad", adSoyad);
        komut.Parameters.AddWithValue("@rol", (int)rol);
        komut.Parameters.AddWithValue("@ozet", parolaOzeti);
        komut.Parameters.AddWithValue("@tuz", tuz);
        try
        {
            komut.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == MySqlEsyaDeposu.MukerrerKayitHatasi)
        {
            throw new EsZamanlilikHatasi($"'{kullaniciAdi}' kullanıcı adı zaten kullanılıyor.");
        }
        return (int)komut.LastInsertedId;
    }

    public void AktiflikGuncelle(int id, bool aktif)
    {
        using var baglanti = _baglanti.Ac();
        using var komut = new MySqlCommand("UPDATE gorevli SET aktif = @aktif WHERE id = @id;", baglanti);
        komut.Parameters.AddWithValue("@aktif", aktif ? 1 : 0);
        komut.Parameters.AddWithValue("@id", id);
        if (komut.ExecuteNonQuery() != 1) throw new EsZamanlilikHatasi("Görevli bulunamadı.");
    }

    public void ParolaGuncelle(int id, byte[] parolaOzeti, byte[] tuz)
    {
        using var baglanti = _baglanti.Ac();
        using var komut = new MySqlCommand("UPDATE gorevli SET parola_ozeti = @ozet, tuz = @tuz WHERE id = @id;", baglanti);
        komut.Parameters.AddWithValue("@ozet", parolaOzeti);
        komut.Parameters.AddWithValue("@tuz", tuz);
        komut.Parameters.AddWithValue("@id", id);
        if (komut.ExecuteNonQuery() != 1) throw new EsZamanlilikHatasi("Görevli bulunamadı.");
    }

    private List<GorevliHesabi> Sorgula(string sql, params (string Ad, object Deger)[] parametreler)
    {
        using var baglanti = _baglanti.Ac();
        using var komut = new MySqlCommand(sql, baglanti);
        foreach (var (ad, deger) in parametreler)
            komut.Parameters.AddWithValue(ad, deger);

        var liste = new List<GorevliHesabi>();
        using var o = komut.ExecuteReader();
        while (o.Read())
        {
            var gorevli = new Gorevli(o.Sayi("id"), o.Metin("kullanici_adi"), o.Metin("ad_soyad"), (GorevliRolu)o.Sayi("rol"));
            liste.Add(new GorevliHesabi(gorevli,
                (byte[])o.GetValue(o.GetOrdinal("parola_ozeti")),
                (byte[])o.GetValue(o.GetOrdinal("tuz")),
                o.Sayi("aktif") == 1));
        }
        return liste;
    }
}
