using System.Text.RegularExpressions;
using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.BLL;

/// <summary>
/// Giriş yapmadan kullanılan ziyaretçi işlemleri: eşyasını kaybeden kişi kendi kayıp ilanını bırakır
/// ve sonra ilan numarası + telefonuyla durumunu sorgular.
///
/// İş kuralları:
///  K19. Giriş yapmadan herkes büroda bekleyen eşyaların listesini görür; yalnızca takip no, ad, kategori,
///       bulunduğu yer ve tarih gösterilir. Tarif, renk, seri no, belgedeki kimlik no ve bulan kişi gizlidir:
///       teslimde sahibin bunları kendisinin söylemesi istenir. Eşleştirme ve teslim görevlinindir.
///  K20. Aynı telefon numarasıyla en fazla 3 açık ilan bırakılabilir.
///  K21. İlan sorgusu için ilan numarası ve ilandaki telefon birlikte doğru girilmelidir;
///       hangisinin yanlış olduğu söylenmez.
/// </summary>
public class ZiyaretciServisi
{
    public const int TelefonBasinaAcikIlan = 3;
    private static readonly Regex IlanNoDeseni = new(@"^(KI-?)?(\d+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private const string BulunamadiMesaji = "Bu ilan numarası ve telefonla eşleşen bir ilan bulunamadı. Bilgileri kontrol edin.";

    private readonly IIlanDeposu _ilanDepo;
    private readonly IEsyaDeposu _esyaDepo;
    private readonly Func<DateTime> _saat;
    private readonly Eslestirici _eslestirici;

    public ZiyaretciServisi(IIlanDeposu ilanDepo, IEsyaDeposu esyaDepo, Func<DateTime>? saat = null)
    {
        _ilanDepo = ilanDepo;
        _esyaDepo = esyaDepo;
        _saat = saat ?? (() => DateTime.Now);
        _eslestirici = new Eslestirici();
    }

    public IReadOnlyList<EsyaKategorisi> KategorileriGetir() => _esyaDepo.KategorileriListele();

    /// <summary>
    /// Herkese açık eşya listesi (K19): yalnızca sahibini bekleyen eşyalar, gizli alanlar olmadan.
    /// Arama ad, kategori ve yerde yapılır; tarifte aranmaz (tarifi deneyerek öğrenmek engellensin).
    /// </summary>
    public IReadOnlyList<HerkeseAcikEsya> BekleyenEsyalar(string? arama = null, int? kategoriId = null)
    {
        var liste = _esyaDepo.Listele(new EsyaFiltresi { KategoriId = kategoriId, Durum = EsyaDurumu.Bekliyor })
            .Select(e => new HerkeseAcikEsya(e.Id, e.TakipNo, e.Ad, e.Kategori.Ad, e.BulunduguYer, e.BulunmaTarihi.Date));

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var takip = Regex.Match(arama.Trim(), @"^KE-?(\d+)$", RegexOptions.IgnoreCase);
            if (takip.Success && int.TryParse(takip.Groups[1].Value, out var id))
                liste = liste.Where(e => e.Id == id);
            else
            {
                var aranan = Metin.Kelimeler(arama);
                if (aranan.Count > 0)
                    liste = liste.Where(e => Metin.OrtakKelimeler(arama, $"{e.Ad} {e.Kategori} {e.BulunduguYer}").Count >= aranan.Count);
            }
        }
        return liste.OrderByDescending(e => e.BulunmaTarihi).ThenByDescending(e => e.Id).ToList();
    }

    /// <summary>Ziyaretçinin kendi ilanını kaydeder. Başarılıysa mesajda ilan numarası verilir.</summary>
    public IslemSonucu IlanBirak(KayipIlani ilan)
    {
        var hata = IlanKurallari.Hata(ilan, _saat());
        if (hata is not null) return IslemSonucu.Hata(hata);
        IlanKurallari.Temizle(ilan);

        // K20
        var acikSayisi = _ilanDepo.Listele(IlanDurumu.Acik).Count(i => i.SahipTelefon == ilan.SahipTelefon);
        if (acikSayisi >= TelefonBasinaAcikIlan)
            return IslemSonucu.Hata($"Bu telefon numarasıyla zaten {acikSayisi} açık ilanınız var. Yeni ilan için büro görevlisine başvurun.");

        ilan.KaydedenGorevliId = null; // ziyaretçi bıraktı
        ilan.OlusturmaZamani = _saat();
        _ilanDepo.Ekle(ilan);

        return IslemSonucu.Basari(
            $"İlanınız alındı. İlan numaranız: {ilan.IlanNo}\n\n" +
            "Bu numarayı not edin. Eşyanız bulunursa sizi arayacağız; " +
            "ilan numaranız ve telefonunuzla durumu buradan da sorgulayabilirsiniz.");
    }

    /// <summary>İlan numarası ve telefonla ilanın durumunu sorgular (K21).</summary>
    public IslemSonucu IlanSorgula(string ilanNo, string telefon)
    {
        var eslesme = IlanNoDeseni.Match((ilanNo ?? "").Trim());
        if (!eslesme.Success || !int.TryParse(eslesme.Groups[2].Value, out var id))
            return IslemSonucu.Hata("İlan numarasını KI-0001 biçiminde girin.");

        var ilan = _ilanDepo.Getir(id);
        if (ilan is null || ilan.SahipTelefon != TelefonKontrol.Rakamlar(telefon))
            return IslemSonucu.Hata(BulunamadiMesaji);

        switch (ilan.Durum)
        {
            case IlanDurumu.Eslesti:
                var esya = ilan.EslesenEsyaId is int esyaId ? _esyaDepo.Getir(esyaId) : null;
                if (esya?.Durum == EsyaDurumu.TeslimEdildi)
                    return IslemSonucu.Basari($"{ilan.IlanNo}: Eşyanız {esya.Teslim!.TeslimTarihi:dd.MM.yyyy} tarihinde teslim edildi.");
                return IslemSonucu.Basari(
                    $"{ilan.IlanNo}: Eşyanız bulundu!\n\nKimliğinizle kayıp eşya bürosuna gelin ve görevliye bu takip numarasını söyleyin: " +
                    $"{esya?.TakipNo ?? "-"}. Teslim sırasında eşyayı tarif etmeniz istenecek.");

            case IlanDurumu.Kapandi:
                return IslemSonucu.Basari($"{ilan.IlanNo}: Bu ilan kapatılmış. Sorunuz varsa büroya başvurun.");

            default:
                var bekleyenler = _esyaDepo.Listele(new EsyaFiltresi { KategoriId = ilan.Kategori.Id, Durum = EsyaDurumu.Bekliyor });
                bool benzerVar = _eslestirici.AdaylariBul(ilan, bekleyenler).Count > 0;
                // K19: eşyaların ayrıntısı ziyaretçiye gösterilmez.
                return IslemSonucu.Basari(benzerVar
                    ? $"{ilan.IlanNo}: İlanınız açık. Büroda eşyanıza benzeyen kayıtlar var; görevli inceleyip sizi arayacak."
                    : $"{ilan.IlanNo}: İlanınız açık. Henüz benzer bir eşya bulunmadı; bulunduğunda sizi arayacağız.");
        }
    }
}

/// <summary>Herkese açık listede gösterilen eşya bilgisi; tarif, renk, seri no ve kimlik no yoktur (K19).</summary>
public sealed record HerkeseAcikEsya(int Id, string TakipNo, string Ad, string Kategori, string BulunduguYer, DateTime BulunmaTarihi);

/// <summary>İlan kaydında görevli ve ziyaretçi için ortak kontroller (K12).</summary>
internal static class IlanKurallari
{
    public static string? Hata(KayipIlani ilan, DateTime simdi)
    {
        if (string.IsNullOrWhiteSpace(ilan.EsyaAdi))
            return "Kaybolan eşyanın adı girilmelidir.";
        if (ilan.KayipTarihi.Date > simdi.Date)
            return "Kayıp tarihi bugünden ileri bir tarih olamaz.";
        if (string.IsNullOrWhiteSpace(ilan.SahipAdSoyad))
            return "İlan sahibinin adı soyadı girilmelidir.";
        if (TelefonKontrol.Rakamlar(ilan.SahipTelefon).Length < 10)
            return "İlan sahibine ulaşmak için geçerli bir telefon numarası girilmelidir (en az 10 hane).";
        var kimlik = string.IsNullOrWhiteSpace(ilan.SahipKimlikNo) ? null : ilan.SahipKimlikNo.Trim();
        if (ilan.Kategori is KimlikBelgesiKategori && kimlik is null)
            return "Kimlik belgesi ilanında sahibin T.C. kimlik numarası zorunludur; bulunan belgeyle karşılaştırılır.";
        if (kimlik is not null && !KimlikNoKontrol.Gecerli(kimlik))
            return "T.C. kimlik numarası 11 haneli olmalı ve 0 ile başlamamalıdır.";
        return null;
    }

    public static void Temizle(KayipIlani ilan)
    {
        ilan.EsyaAdi = ilan.EsyaAdi.Trim();
        ilan.SahipAdSoyad = ilan.SahipAdSoyad.Trim();
        ilan.SahipTelefon = TelefonKontrol.Rakamlar(ilan.SahipTelefon);
        ilan.SahipKimlikNo = string.IsNullOrWhiteSpace(ilan.SahipKimlikNo) ? null : ilan.SahipKimlikNo.Trim();
    }
}
