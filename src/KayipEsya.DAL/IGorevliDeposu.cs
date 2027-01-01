using KayipEsya.Entities;

namespace KayipEsya.DAL;

/// <summary>Görevli hesaplarına erişim.</summary>
public interface IGorevliDeposu
{
    /// <summary>Kullanıcı adına göre hesabı (parola özeti ve tuzla birlikte) getirir; yoksa null.</summary>
    GorevliHesabi? KullaniciAdiylaGetir(string kullaniciAdi);

    GorevliHesabi? Getir(int id);

    /// <summary>Bütün hesaplar, ada göre.</summary>
    IReadOnlyList<GorevliHesabi> Listele();

    /// <summary>Yeni hesabı aktif olarak ekler ve Id'yi döndürür. Kullanıcı adı alınmışsa <see cref="EsZamanlilikHatasi"/>.</summary>
    int Ekle(string kullaniciAdi, string adSoyad, GorevliRolu rol, byte[] parolaOzeti, byte[] tuz);

    void AktiflikGuncelle(int id, bool aktif);

    void ParolaGuncelle(int id, byte[] parolaOzeti, byte[] tuz);
}

/// <summary>Kayıp ilanlarına erişim.</summary>
public interface IIlanDeposu
{
    int Ekle(KayipIlani ilan);
    KayipIlani? Getir(int id);

    /// <summary>Durum null ise bütün ilanlar, yeniden eskiye.</summary>
    IReadOnlyList<KayipIlani> Listele(IlanDurumu? durum);

    /// <summary>Açık ilanın bilgilerini günceller. İlan açık değilse <see cref="EsZamanlilikHatasi"/>.</summary>
    void Guncelle(KayipIlani ilan);

    /// <summary>Eşyanın bağlı olduğu ilanı getirir; yoksa null.</summary>
    KayipIlani? EsyayaBagliIlan(int esyaId);

    /// <summary>
    /// İlanı "Eşleşti" olarak kaydeder. İlan bu arada açık olmaktan çıktıysa veya
    /// eşya başka bir ilana bağlandıysa <see cref="EsZamanlilikHatasi"/> fırlatır.
    /// </summary>
    void EslesmeKaydet(KayipIlani ilan);

    /// <summary>İlanı "Kapandı" olarak kaydeder. İlan açık değilse <see cref="EsZamanlilikHatasi"/>.</summary>
    void KapatmaKaydet(KayipIlani ilan);
}

/// <summary>
/// Uygulamanın birlikte kullandığı depolar. Bağlantı ekranı ya üçünü de MySQL'e bağlı,
/// ya da üçünü de örnek verili bellek depoları olarak oluşturur.
/// </summary>
public sealed class DepoSeti
{
    public DepoSeti(IEsyaDeposu esya, IGorevliDeposu gorevli, IIlanDeposu ilan, string kaynakAciklamasi)
    {
        Esya = esya;
        Gorevli = gorevli;
        Ilan = ilan;
        KaynakAciklamasi = kaynakAciklamasi;
    }

    public IEsyaDeposu Esya { get; }
    public IGorevliDeposu Gorevli { get; }
    public IIlanDeposu Ilan { get; }
    public string KaynakAciklamasi { get; }

    /// <summary>Örnek kayıtlarla, bellekte çalışan depolar.</summary>
    public static DepoSeti Bellek(bool ornekVeriYukle = true)
    {
        var esya = new BellekEsyaDeposu(ornekVeriYukle);
        return new DepoSeti(esya, new BellekGorevliDeposu(), new BellekIlanDeposu(esya, ornekVeriYukle),
            "Örnek veri (bellekte)");
    }

    /// <summary>Bölüm MySQL sunucusuna bağlı depolar.</summary>
    public static DepoSeti MySql(string sunucu, uint port, string veritabani, string kullanici, string parola)
    {
        var baglanti = MySqlBaglantisi.Kur(sunucu, port, veritabani, kullanici, parola);
        return new DepoSeti(new MySqlEsyaDeposu(baglanti), new MySqlGorevliDeposu(baglanti),
            new MySqlIlanDeposu(baglanti),
            // Veritabanı adı öğrenci kullanıcı adını içerebildiği için ekranda (ve videoda) gösterilmez.
            "MySQL (bölüm sunucusu)");
    }
}
