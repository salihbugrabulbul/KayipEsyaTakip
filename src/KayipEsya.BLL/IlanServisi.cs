using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.BLL;

/// <summary>
/// Kayıp ilanları ve bulunan eşyalarla eşleştirme.
///
/// İş kuralları:
///  K10. Yalnızca açık ilan, aynı kategorideki ve "Bekliyor" durumundaki eşyayla eşleştirilebilir;
///       bir eşya en fazla bir ilanla eşleştirilir.
///  K11. Eşleşme adayı olması için eşya kayıp tarihinden en fazla 1 gün önce bulunmuş olabilir ve
///       benzerlik puanı en az <see cref="Eslestirici.EnDusukPuan"/> olmalıdır.
///  K12. İlan sahibinin adı ve telefonu zorunludur; kimlik belgesi ilanında sahibin T.C. no'su zorunludur.
///  K14. Yalnızca açık ilan düzenlenebilir.
/// </summary>
public class IlanServisi
{
    private readonly IIlanDeposu _ilanDepo;
    private readonly IEsyaDeposu _esyaDepo;
    private readonly Gorevli _oturum;
    private readonly Func<DateTime> _saat;
    private readonly Eslestirici _eslestirici;

    public IlanServisi(IIlanDeposu ilanDepo, IEsyaDeposu esyaDepo, Gorevli oturum,
                       Func<DateTime>? saat = null, Eslestirici? eslestirici = null)
    {
        _ilanDepo = ilanDepo;
        _esyaDepo = esyaDepo;
        _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));
        _saat = saat ?? (() => DateTime.Now);
        _eslestirici = eslestirici ?? new Eslestirici();
    }

    public IReadOnlyList<EsyaKategorisi> KategorileriGetir() => _esyaDepo.KategorileriListele();

    public IReadOnlyList<KayipIlani> Listele(IlanDurumu? durum) => _ilanDepo.Listele(durum);

    public KayipIlani? Getir(int id) => _ilanDepo.Getir(id);

    public IslemSonucu IlanKaydet(KayipIlani ilan)
    {
        var hata = IlanHatasi(ilan);
        if (hata is not null) return IslemSonucu.Hata(hata);
        Temizle(ilan);
        ilan.KaydedenGorevliId = _oturum.Id;
        ilan.OlusturmaZamani = _saat();

        _ilanDepo.Ekle(ilan);

        int adaySayisi = AdaylariGetir(ilan.Id).Count;
        return IslemSonucu.Basari(adaySayisi == 0
            ? $"{ilan.IlanNo} kaydedildi. Şu an büroda benzer bir eşya yok; yeni eşya kaydedildiğinde karşılaştırılacak."
            : $"{ilan.IlanNo} kaydedildi. Büroda bu ilana benzeyen {adaySayisi} eşya var; adayları inceleyin.");
    }

    /// <summary>Açık bir ilanın bilgilerini düzeltir (K14).</summary>
    public IslemSonucu IlanGuncelle(KayipIlani ilan)
    {
        var kayitli = _ilanDepo.Getir(ilan.Id);
        if (kayitli is null) return IslemSonucu.Hata("İlan bulunamadı. Listeyi yenileyin.");
        if (kayitli.Durum != IlanDurumu.Acik)
            return IslemSonucu.Hata($"{kayitli.IlanNo} {kayitli.DurumMetni.ToLower()}; yalnızca açık ilan düzenlenebilir.");

        var hata = IlanHatasi(ilan);
        if (hata is not null) return IslemSonucu.Hata(hata);
        Temizle(ilan);
        try
        {
            _ilanDepo.Guncelle(ilan);
        }
        catch (EsZamanlilikHatasi ex)
        {
            return IslemSonucu.Hata(ex.Message);
        }

        int adaySayisi = AdaylariGetir(ilan.Id).Count;
        return IslemSonucu.Basari($"{ilan.IlanNo} güncellendi. Büroda bu ilana benzeyen {adaySayisi} eşya var.");
    }

    private string? IlanHatasi(KayipIlani ilan) => IlanKurallari.Hata(ilan, _saat());

    private static void Temizle(KayipIlani ilan) => IlanKurallari.Temizle(ilan);

    /// <summary>Açık bir ilan için büroda bekleyen aday eşyalar, puana göre.</summary>
    public IReadOnlyList<EslesmeAdayi> AdaylariGetir(int ilanId)
    {
        var ilan = _ilanDepo.Getir(ilanId);
        if (ilan is null || ilan.Durum != IlanDurumu.Acik) return Array.Empty<EslesmeAdayi>();

        var bekleyenler = _esyaDepo.Listele(new EsyaFiltresi { KategoriId = ilan.Kategori.Id, Durum = EsyaDurumu.Bekliyor });
        return _eslestirici.AdaylariBul(ilan, BagliOlmayanlar(bekleyenler));
    }

    /// <summary>Yeni kaydedilen bir eşyaya benzeyen açık ilanlar. Eşya kaydından sonra görevliye gösterilir.</summary>
    public IReadOnlyList<EslesmeAdayi> EsyaIcinAcikIlanlar(int esyaId)
    {
        var esya = _esyaDepo.Getir(esyaId);
        if (esya is null || _ilanDepo.EsyayaBagliIlan(esyaId) is not null) return Array.Empty<EslesmeAdayi>();
        return _eslestirici.AdaylariBul(esya, _ilanDepo.Listele(IlanDurumu.Acik));
    }

    public IslemSonucu Eslestir(int ilanId, int esyaId)
    {
        var ilan = _ilanDepo.Getir(ilanId);
        if (ilan is null) return IslemSonucu.Hata("İlan bulunamadı. Listeyi yenileyin.");
        var esya = _esyaDepo.Getir(esyaId);
        if (esya is null) return IslemSonucu.Hata("Eşya bulunamadı. Listeyi yenileyin.");

        // K10: eşya başka bir ilana bağlıysa reddet.
        var digerIlan = _ilanDepo.EsyayaBagliIlan(esyaId);
        if (digerIlan is not null)
            return IslemSonucu.Hata($"{esya.TakipNo} daha önce {digerIlan.IlanNo} ile eşleştirildi. Bir eşya yalnızca bir ilanla eşleştirilebilir.");

        try
        {
            ilan.Eslestir(esya, _saat()); // durum ve kategori kontrolleri sınıfın içinde
            _ilanDepo.EslesmeKaydet(ilan);
        }
        catch (Exception ex) when (ex is InvalidOperationException or EsZamanlilikHatasi)
        {
            return IslemSonucu.Hata(ex.Message);
        }

        return IslemSonucu.Basari(
            $"{ilan.IlanNo}, {esya.TakipNo} ({esya.Ad}) ile eşleştirildi. Sahibine haber verin: {ilan.SahipAdSoyad}, {ilan.SahipTelefon}. " +
            "Eşya geldiğinde teslim, kategorinin teslim şartıyla yapılır.");
    }

    public IslemSonucu Kapat(int ilanId)
    {
        var ilan = _ilanDepo.Getir(ilanId);
        if (ilan is null) return IslemSonucu.Hata("İlan bulunamadı. Listeyi yenileyin.");
        try
        {
            ilan.Kapat();
            _ilanDepo.KapatmaKaydet(ilan);
        }
        catch (Exception ex) when (ex is InvalidOperationException or EsZamanlilikHatasi)
        {
            return IslemSonucu.Hata(ex.Message);
        }
        return IslemSonucu.Basari($"{ilan.IlanNo} kapatıldı.");
    }

    private IEnumerable<BulunanEsya> BagliOlmayanlar(IEnumerable<BulunanEsya> esyalar)
    {
        var bagliIdler = _ilanDepo.Listele(IlanDurumu.Eslesti)
                                  .Where(i => i.EslesenEsyaId.HasValue)
                                  .Select(i => i.EslesenEsyaId!.Value).ToHashSet();
        return esyalar.Where(e => !bagliIdler.Contains(e.Id));
    }
}
