using System.Text.RegularExpressions;
using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.BLL;

/// <summary>
/// Kayıp eşya bürosunun iş mantığı. Formlar yalnızca servisleri çağırır.
/// Girdiyi doğrular, iş kurallarını uygular ve veri erişimi için depoları kullanır.
///
/// İş kuralları:
///  K1. Eşya adı, kategori ve bulunduğu yer zorunludur; bulunma tarihi bugünden ileri olamaz.
///  K2. Kimlik belgesi kaydında belgedeki 11 haneli T.C. kimlik no zorunludur.
///  K3. Yalnızca "Bekliyor" durumundaki eşya teslim edilebilir (bir eşya bir kez teslim edilir).
///  K4. Teslim alan kişinin adı, 11 haneli kimlik no'su ve telefonu zorunludur.
///  K5. Kategoriye özel teslim şartı sağlanmalıdır (kimlik eşleşmesi, seri no eşleşmesi, tarif).
///  K6. Saklama süresi dolmadan eşya elden çıkarılamaz.
///  K7. Elden çıkarmayı yalnızca yönetici rolündeki görevli yapabilir.
///  K8. Elden çıkarmada açıklama (en az 10 karakter) zorunludur; bir ilanla eşleşmiş eşya elden çıkarılamaz.
///  K9. Elden çıkarma türü kategoriye uygun olmalıdır (kimlik belgesi yalnızca kuruma iade edilir).
///  K13. Yalnızca "Bekliyor" durumundaki eşya düzenlenebilir; ilanla eşleşmiş eşyanın kategorisi değiştirilemez.
/// </summary>
public class EsyaServisi
{
    private static readonly Regex TakipNoDeseni = new(@"^KE-?(\d+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly IEsyaDeposu _depo;
    private readonly IIlanDeposu _ilanDepo;
    private readonly Gorevli _oturum;
    private readonly Func<DateTime> _saat;

    /// <param name="depo">Eşya verisi (bellek veya MySQL).</param>
    /// <param name="ilanDepo">Kayıp ilanları; eşleşmiş eşyanın elden çıkarılmasını engellemek için.</param>
    /// <param name="oturum">Giriş yapan görevli. Kayıt, teslim ve elden çıkarmada onun adı tutulur.</param>
    /// <param name="saat">Şu anki zamanı veren fonksiyon. Senaryolarda tarihi sabitlemek için değiştirilebilir.</param>
    public EsyaServisi(IEsyaDeposu depo, IIlanDeposu ilanDepo, Gorevli oturum, Func<DateTime>? saat = null)
    {
        _depo = depo;
        _ilanDepo = ilanDepo;
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));
        _saat = saat ?? (() => DateTime.Now);
    }

    public Gorevli Oturum => _oturum;

    public IReadOnlyList<EsyaKategorisi> KategorileriGetir() => _depo.KategorileriListele();

    public BulunanEsya? Getir(int id) => _depo.Getir(id);

    /// <summary>Eşyanın bağlı olduğu kayıp ilanı (varsa). Ayrıntı ekranında gösterilir.</summary>
    public KayipIlani? BagliIlan(int esyaId) => _ilanDepo.EsyayaBagliIlan(esyaId);

    /// <summary>
    /// Aranan metin bir takip numarasıysa (KE-0007, ke7) doğrudan o kaydı, değilse metni içeren kayıtları getirir.
    /// </summary>
    public IReadOnlyList<BulunanEsya> Ara(string? metin, int? kategoriId = null, EsyaDurumu? durum = null)
    {
        var filtre = new EsyaFiltresi { KategoriId = kategoriId, Durum = durum };
        var m = (metin ?? "").Trim();
        var eslesme = TakipNoDeseni.Match(m);
        if (eslesme.Success && int.TryParse(eslesme.Groups[1].Value, out var id))
            filtre.Id = id;
        else if (m.Length > 0)
            filtre.Metin = m;

        return _depo.Listele(filtre);
    }

    /// <summary>Saklama süresi dolmuş ve hâlâ sahibini bekleyen eşyalar.</summary>
    public IReadOnlyList<BulunanEsya> SuresiDolanlar()
    {
        var bugun = _saat();
        return _depo.Listele(new EsyaFiltresi { Durum = EsyaDurumu.Bekliyor })
                    .Where(e => e.SaklamaSuresiDolduMu(bugun))
                    .ToList();
    }

    public IslemSonucu EsyaKaydet(BulunanEsya esya)
    {
        var hata = KayitHatasi(esya);
        if (hata is not null) return IslemSonucu.Hata(hata);

        Temizle(esya);
        esya.KaydedenGorevliId = _oturum.Id;
        esya.KaydedenGorevliAdi = _oturum.AdSoyad;

        _depo.Ekle(esya);
        return IslemSonucu.Basari(
            $"{esya.TakipNo} numarasıyla kaydedildi. Saklama süresi {esya.SaklamaBitisTarihi:dd.MM.yyyy} tarihinde doluyor.");
    }

    /// <summary>Bekleyen bir eşyanın bilgilerini düzeltir (K13). <paramref name="esya"/> düzenlenmiş hâldir; Id'si dolu olmalıdır.</summary>
    public IslemSonucu EsyaGuncelle(BulunanEsya esya)
    {
        var kayitli = _depo.Getir(esya.Id);
        if (kayitli is null)
            return IslemSonucu.Hata("Eşya bulunamadı. Listeyi yenileyin.");
        if (kayitli.Durum != EsyaDurumu.Bekliyor)
            return IslemSonucu.Hata($"{kayitli.TakipNo} {kayitli.DurumMetni.ToLower()}; işlemi tamamlanmış eşya düzenlenemez.");
        if (kayitli.Kategori.Id != esya.Kategori.Id && _ilanDepo.EsyayaBagliIlan(esya.Id) is { } ilan)
            return IslemSonucu.Hata($"{kayitli.TakipNo}, {ilan.IlanNo} ilanıyla eşleştiği için kategorisi değiştirilemez.");

        var hata = KayitHatasi(esya);
        if (hata is not null) return IslemSonucu.Hata(hata);

        Temizle(esya);
        try
        {
            _depo.Guncelle(esya);
        }
        catch (EsZamanlilikHatasi ex)
        {
            return IslemSonucu.Hata(ex.Message);
        }
        return IslemSonucu.Basari($"{esya.TakipNo} güncellendi. Saklama süresi {esya.SaklamaBitisTarihi:dd.MM.yyyy} tarihinde doluyor.");
    }

    /// <summary>K1 ve K2: kayıt ve düzenlemede aynı kontroller. Hata yoksa null.</summary>
    private string? KayitHatasi(BulunanEsya esya)
    {
        // K1
        if (string.IsNullOrWhiteSpace(esya.Ad))
            return "Eşya adı boş bırakılamaz.";
        if (esya.Ad.Trim().Length > 100)
            return "Eşya adı en fazla 100 karakter olabilir.";
        if (string.IsNullOrWhiteSpace(esya.BulunduguYer))
            return "Eşyanın bulunduğu yer girilmelidir.";
        if (esya.BulunmaTarihi.Date > _saat().Date)
            return "Bulunma tarihi bugünden ileri bir tarih olamaz.";

        // K2 ve kategoriye özel diğer kayıt kuralları (çok biçimli çağrı)
        return esya.Kategori.KayitDogrula(esya);
    }

    private static void Temizle(BulunanEsya esya)
    {
        esya.Ad = esya.Ad.Trim();
        esya.BulunduguYer = esya.BulunduguYer.Trim();
        esya.SeriNo = string.IsNullOrWhiteSpace(esya.SeriNo) ? null : esya.SeriNo.Trim();
        esya.BelgeKimlikNo = string.IsNullOrWhiteSpace(esya.BelgeKimlikNo) ? null : esya.BelgeKimlikNo.Trim();
    }

    public IslemSonucu TeslimEt(int esyaId, TeslimBilgisi bilgi)
    {
        // K4
        if (string.IsNullOrWhiteSpace(bilgi.AdSoyad))
            return IslemSonucu.Hata("Teslim alan kişinin adı soyadı girilmelidir.");
        if (!KimlikNoKontrol.Gecerli(bilgi.KimlikNo))
            return IslemSonucu.Hata("Teslim alan kişinin kimlik numarası 11 haneli olmalı ve 0 ile başlamamalıdır.");
        var telefon = TelefonKontrol.Rakamlar(bilgi.Telefon);
        if (telefon.Length < 10)
            return IslemSonucu.Hata("Geçerli bir telefon numarası girilmelidir (en az 10 hane).");

        // Kaydın güncel hâlini depodan oku: ekrandaki liste eski olabilir.
        var esya = _depo.Getir(esyaId);
        if (esya is null)
            return IslemSonucu.Hata("Eşya bulunamadı. Listeyi yenileyin.");

        // K3
        if (esya.Durum != EsyaDurumu.Bekliyor)
            return IslemSonucu.Hata(esya.Durum == EsyaDurumu.TeslimEdildi
                ? $"{esya.TakipNo} daha önce {esya.Teslim?.AdSoyad} adlı kişiye {esya.Teslim?.TeslimTarihi:dd.MM.yyyy} tarihinde teslim edildi. İkinci kez teslim edilemez."
                : $"{esya.TakipNo} elden çıkarıldığı için teslim edilemez.");

        // K5: hangi kuralın çalışacağını kategorinin gerçek türü belirler.
        var kategoriHatasi = esya.Kategori.TeslimDogrula(esya, bilgi);
        if (kategoriHatasi is not null)
            return IslemSonucu.Hata(kategoriHatasi);

        try
        {
            esya.TeslimEt(new TeslimKaydi(esya.Id, bilgi.AdSoyad.Trim(), bilgi.KimlikNo.Trim(), telefon, _saat(),
                _oturum.Id, _oturum.AdSoyad));
            _depo.TeslimKaydet(esya);
        }
        catch (Exception ex) when (ex is InvalidOperationException or EsZamanlilikHatasi)
        {
            return IslemSonucu.Hata(ex.Message);
        }

        return IslemSonucu.Basari($"{esya.TakipNo} ({esya.Ad}) {esya.Teslim!.AdSoyad} adlı kişiye teslim edildi.");
    }

    public IslemSonucu EldenCikar(int esyaId, EldenCikarmaTuru tur, string aciklama)
    {
        // K7
        if (!_oturum.EldenCikarabilirMi)
            return IslemSonucu.Hata("Elden çıkarma işlemini yalnızca yönetici yapabilir.");

        // K8
        var a = (aciklama ?? "").Trim();
        if (a.Length < 10)
            return IslemSonucu.Hata("Elden çıkarma açıklaması en az 10 karakter olmalıdır (kime bağışlandı, nasıl imha edildi, hangi kuruma verildi).");
        if (a.Length > 200)
            return IslemSonucu.Hata("Açıklama en fazla 200 karakter olabilir.");

        var esya = _depo.Getir(esyaId);
        if (esya is null)
            return IslemSonucu.Hata("Eşya bulunamadı. Listeyi yenileyin.");

        var ilan = _ilanDepo.EsyayaBagliIlan(esyaId);
        if (ilan is not null)
            return IslemSonucu.Hata($"{esya.TakipNo}, {ilan.IlanNo} numaralı ilanla eşleştirildi. Sahibi {ilan.SahipAdSoyad} ({ilan.SahipTelefon}) bulunduğu için elden çıkarılamaz.");

        try
        {
            // K6 ve K9 sınıfın içinde kontrol edilir.
            esya.EldenCikar(new EldenCikarmaKaydi(_saat(), tur, a, _oturum.Id, _oturum.AdSoyad));
            _depo.EldenCikarmaKaydet(esya);
        }
        catch (Exception ex) when (ex is InvalidOperationException or EsZamanlilikHatasi)
        {
            return IslemSonucu.Hata(ex.Message);
        }

        return IslemSonucu.Basari($"{esya.TakipNo} ({esya.Ad}) elden çıkarıldı: {tur.Metin()}.");
    }
}

internal static class TelefonKontrol
{
    public static string Rakamlar(string? telefon) =>
        new((telefon ?? "").Where(char.IsAsciiDigit).ToArray());
}
