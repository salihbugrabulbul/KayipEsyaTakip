using System.Security.Cryptography;
using System.Text;
using KayipEsya.Entities;

namespace KayipEsya.DAL;

/// <summary>
/// Örnek veriyle çalışırken kullanılan görevli hesapları.
/// Parola özetleri database/02_ornek_veri.sql'deki hesaplarla aynı yöntemle (PBKDF2-SHA256) üretilir.
/// Örnek hesaplar: yonetici / Yonetici123 ve gorevli / Gorevli123.
/// </summary>
public class BellekGorevliDeposu : IGorevliDeposu
{
    private readonly Dictionary<int, GorevliHesabi> _hesaplar = new();
    private int _sonId;

    public BellekGorevliDeposu()
    {
        OrnekEkle("yonetici", "Selin Aydın", GorevliRolu.Yonetici, "Yonetici123", "kayipesya-tuz-01");
        OrnekEkle("gorevli", "Murat Çelik", GorevliRolu.Gorevli, "Gorevli123", "kayipesya-tuz-02");
    }

    public GorevliHesabi? KullaniciAdiylaGetir(string kullaniciAdi)
    {
        var ad = (kullaniciAdi ?? "").Trim();
        return _hesaplar.Values.FirstOrDefault(h =>
            string.Equals(h.Gorevli.KullaniciAdi, ad, StringComparison.OrdinalIgnoreCase));
    }

    public GorevliHesabi? Getir(int id) => _hesaplar.GetValueOrDefault(id);

    public IReadOnlyList<GorevliHesabi> Listele() =>
        _hesaplar.Values.OrderBy(h => h.Gorevli.AdSoyad, StringComparer.CurrentCulture).ToList();

    public int Ekle(string kullaniciAdi, string adSoyad, GorevliRolu rol, byte[] parolaOzeti, byte[] tuz)
    {
        if (KullaniciAdiylaGetir(kullaniciAdi) is not null)
            throw new EsZamanlilikHatasi($"'{kullaniciAdi}' kullanıcı adı zaten kullanılıyor.");
        var id = ++_sonId;
        _hesaplar[id] = new GorevliHesabi(new Gorevli(id, kullaniciAdi, adSoyad, rol), parolaOzeti, tuz, aktif: true);
        return id;
    }

    public void AktiflikGuncelle(int id, bool aktif)
    {
        var h = _hesaplar.GetValueOrDefault(id) ?? throw new EsZamanlilikHatasi("Görevli bulunamadı.");
        _hesaplar[id] = new GorevliHesabi(h.Gorevli, h.ParolaOzeti, h.Tuz, aktif);
    }

    public void ParolaGuncelle(int id, byte[] parolaOzeti, byte[] tuz)
    {
        var h = _hesaplar.GetValueOrDefault(id) ?? throw new EsZamanlilikHatasi("Görevli bulunamadı.");
        _hesaplar[id] = new GorevliHesabi(h.Gorevli, parolaOzeti, tuz, h.Aktif);
    }

    private void OrnekEkle(string kadi, string ad, GorevliRolu rol, string parola, string tuzMetni)
    {
        // Örnek hesapların tuzu sabittir ki SQL betiğindeki özetle aynı olsun. Gerçek hesaplarda tuz rastgele üretilir.
        var tuz = SHA256.HashData(Encoding.UTF8.GetBytes(tuzMetni))[..16];
        var ozet = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, ParolaAyarlari.Tekrar, HashAlgorithmName.SHA256, ParolaAyarlari.OzetUzunlugu);
        Ekle(kadi, ad, rol, ozet, tuz);
    }
}

/// <summary>Parola özetleme ayarları. BLL'deki ParolaOzetleyici de bu değerleri kullanır.</summary>
public static class ParolaAyarlari
{
    public const int Tekrar = 100_000;
    public const int OzetUzunlugu = 32;
    public const int TuzUzunlugu = 16;
}
