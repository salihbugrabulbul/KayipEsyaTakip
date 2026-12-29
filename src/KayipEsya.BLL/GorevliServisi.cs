using System.Text.RegularExpressions;
using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.BLL;

/// <summary>
/// Görevli hesaplarının yönetimi.
///
/// İş kuralları:
///  K15. Görevli eklemeyi ve hesabı pasife almayı/aktif etmeyi yalnızca yönetici yapabilir.
///  K16. Kullanıcı adı 3-30 karakterdir; küçük harf, rakam, nokta ve alt çizgi içerir; benzersizdir.
///       Parola en az 8 karakterdir; en az bir harf ve bir rakam içerir.
///  K17. Yönetici kendi hesabını pasife alamaz; sistemde en az bir aktif yönetici kalmalıdır.
///  K18. Parola değiştirmek için eski parola doğru girilmelidir; yeni parola eskisiyle aynı olamaz.
/// </summary>
public class GorevliServisi
{
    private static readonly Regex KullaniciAdiDeseni = new(@"^[a-z0-9._]{3,30}$", RegexOptions.Compiled);

    private readonly IGorevliDeposu _depo;
    private readonly Gorevli _oturum;

    public GorevliServisi(IGorevliDeposu depo, Gorevli oturum)
    {
        _depo = depo;
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));
    }

    public bool YonetebilirMi => _oturum.Rol == GorevliRolu.Yonetici;

    public IReadOnlyList<GorevliHesabi> Listele() => _depo.Listele();

    public IslemSonucu GorevliEkle(string kullaniciAdi, string adSoyad, GorevliRolu rol, string parola, string parolaTekrar)
    {
        // K15
        if (!YonetebilirMi)
            return IslemSonucu.Hata("Görevli eklemeyi yalnızca yönetici yapabilir.");

        // K16
        var kadi = (kullaniciAdi ?? "").Trim().ToLowerInvariant();
        if (!KullaniciAdiDeseni.IsMatch(kadi))
            return IslemSonucu.Hata("Kullanıcı adı 3-30 karakter olmalı; yalnızca küçük harf (Türkçe karakter olmadan), rakam, nokta ve alt çizgi içermelidir.");
        if (string.IsNullOrWhiteSpace(adSoyad))
            return IslemSonucu.Hata("Görevlinin adı soyadı girilmelidir.");
        var parolaHatasi = ParolaHatasi(parola);
        if (parolaHatasi is not null)
            return IslemSonucu.Hata(parolaHatasi);
        if (parola != parolaTekrar)
            return IslemSonucu.Hata("Parolalar birbiriyle aynı değil.");
        if (_depo.KullaniciAdiylaGetir(kadi) is not null)
            return IslemSonucu.Hata($"'{kadi}' kullanıcı adı zaten kullanılıyor.");

        var (ozet, tuz) = ParolaOzetleyici.Olustur(parola);
        try
        {
            _depo.Ekle(kadi, adSoyad.Trim(), rol, ozet, tuz);
        }
        catch (EsZamanlilikHatasi ex)
        {
            return IslemSonucu.Hata(ex.Message);
        }
        return IslemSonucu.Basari($"{adSoyad.Trim()} ({kadi}) {(rol == GorevliRolu.Yonetici ? "yönetici" : "görevli")} olarak eklendi.");
    }

    public IslemSonucu AktiflikDegistir(int gorevliId, bool aktif)
    {
        if (!YonetebilirMi)
            return IslemSonucu.Hata("Hesapları yalnızca yönetici değiştirebilir.");

        var hesap = _depo.Getir(gorevliId);
        if (hesap is null)
            return IslemSonucu.Hata("Görevli bulunamadı. Listeyi yenileyin.");
        if (hesap.Aktif == aktif)
            return IslemSonucu.Hata($"{hesap.Gorevli.AdSoyad} zaten {(aktif ? "aktif" : "pasif")}.");

        // K17
        if (!aktif && hesap.Gorevli.Id == _oturum.Id)
            return IslemSonucu.Hata("Kendi hesabınızı pasife alamazsınız.");
        if (!aktif && hesap.Gorevli.Rol == GorevliRolu.Yonetici &&
            _depo.Listele().Count(h => h.Aktif && h.Gorevli.Rol == GorevliRolu.Yonetici) <= 1)
            return IslemSonucu.Hata("Sistemde en az bir aktif yönetici kalmalıdır.");

        _depo.AktiflikGuncelle(gorevliId, aktif);
        return IslemSonucu.Basari($"{hesap.Gorevli.AdSoyad} {(aktif ? "aktif edildi" : "pasife alındı; artık giriş yapamaz")}.");
    }

    /// <summary>Oturumdaki görevli kendi parolasını değiştirir (K18).</summary>
    public IslemSonucu ParolaDegistir(string eskiParola, string yeniParola, string yeniParolaTekrar)
    {
        var hesap = _depo.Getir(_oturum.Id);
        if (hesap is null)
            return IslemSonucu.Hata("Hesap bulunamadı.");
        if (!ParolaOzetleyici.Dogrula(eskiParola ?? "", hesap.ParolaOzeti, hesap.Tuz))
            return IslemSonucu.Hata("Mevcut parola hatalı.");
        var parolaHatasi = ParolaHatasi(yeniParola);
        if (parolaHatasi is not null)
            return IslemSonucu.Hata(parolaHatasi);
        if (yeniParola != yeniParolaTekrar)
            return IslemSonucu.Hata("Yeni parolalar birbiriyle aynı değil.");
        if (yeniParola == eskiParola)
            return IslemSonucu.Hata("Yeni parola eskisiyle aynı olamaz.");

        var (ozet, tuz) = ParolaOzetleyici.Olustur(yeniParola);
        _depo.ParolaGuncelle(_oturum.Id, ozet, tuz);
        return IslemSonucu.Basari("Parolanız değiştirildi. Bir sonraki girişte yeni parolayı kullanın.");
    }

    private static string? ParolaHatasi(string? parola)
    {
        if (string.IsNullOrEmpty(parola) || parola.Length < 8)
            return "Parola en az 8 karakter olmalıdır.";
        if (!parola.Any(char.IsLetter) || !parola.Any(char.IsDigit))
            return "Parola en az bir harf ve bir rakam içermelidir.";
        return null;
    }
}
