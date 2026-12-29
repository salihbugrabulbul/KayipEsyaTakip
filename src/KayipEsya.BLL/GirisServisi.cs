using System.Security.Cryptography;
using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.BLL;

/// <summary>
/// Görevli girişi. Parolayı veri tabanındaki tuzlu özetle (PBKDF2-SHA256) karşılaştırır.
/// Kullanıcı adının mı parolanın mı yanlış olduğu söylenmez; ikisi için de aynı mesaj verilir.
/// </summary>
public class GirisServisi
{
    private const string HataliGiris = "Kullanıcı adı veya parola hatalı.";

    private readonly IGorevliDeposu _depo;

    public GirisServisi(IGorevliDeposu depo)
    {
        _depo = depo;
    }

    public IslemSonucu GirisYap(string kullaniciAdi, string parola, out Gorevli? gorevli)
    {
        gorevli = null;
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(parola))
            return IslemSonucu.Hata("Kullanıcı adı ve parola girilmelidir.");

        var hesap = _depo.KullaniciAdiylaGetir(kullaniciAdi.Trim());
        if (hesap is null || !ParolaOzetleyici.Dogrula(parola, hesap.ParolaOzeti, hesap.Tuz))
            return IslemSonucu.Hata(HataliGiris);
        if (!hesap.Aktif)
            return IslemSonucu.Hata("Bu hesap pasif durumda. Yöneticinize başvurun.");

        gorevli = hesap.Gorevli;
        return IslemSonucu.Basari($"Hoş geldiniz, {gorevli.AdSoyad}.");
    }
}

/// <summary>Parolayı düz metin olarak saklamadan doğrulamak için tuzlu özet üretir.</summary>
public static class ParolaOzetleyici
{
    /// <summary>Yeni bir parola için rastgele tuz ve özet üretir (ör. yeni görevli eklerken).</summary>
    public static (byte[] Ozet, byte[] Tuz) Olustur(string parola)
    {
        var tuz = RandomNumberGenerator.GetBytes(ParolaAyarlari.TuzUzunlugu);
        return (Ozetle(parola, tuz), tuz);
    }

    public static bool Dogrula(string parola, byte[] beklenenOzet, byte[] tuz)
    {
        var ozet = Ozetle(parola, tuz);
        // Sabit süreli karşılaştırma: kaç baytın tuttuğu süreden anlaşılamaz.
        return CryptographicOperations.FixedTimeEquals(ozet, beklenenOzet);
    }

    private static byte[] Ozetle(string parola, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(parola, tuz, ParolaAyarlari.Tekrar, HashAlgorithmName.SHA256, ParolaAyarlari.OzetUzunlugu);
}
