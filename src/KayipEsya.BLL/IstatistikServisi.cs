using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.BLL;

/// <summary>Bürodaki eşya ve ilanların özet sayıları. İstatistik ekranında gösterilir.</summary>
public class IstatistikServisi
{
    private readonly IEsyaDeposu _esyaDepo;
    private readonly IIlanDeposu _ilanDepo;
    private readonly Func<DateTime> _saat;

    public IstatistikServisi(IEsyaDeposu esyaDepo, IIlanDeposu ilanDepo, Func<DateTime>? saat = null)
    {
        _esyaDepo = esyaDepo;
        _ilanDepo = ilanDepo;
        _saat = saat ?? (() => DateTime.Now);
    }

    public BuroIstatistigi Hesapla()
    {
        var bugun = _saat();
        var esyalar = _esyaDepo.Listele(new EsyaFiltresi());
        var ilanlar = _ilanDepo.Listele(null);

        var kategoriSatirlari = _esyaDepo.KategorileriListele()
            .Select(k => KategoriSatiri.Olustur(k.Ad, esyalar.Where(e => e.Kategori.Id == k.Id).ToList(), bugun))
            .ToList();

        var teslimSureleri = esyalar.Where(e => e.Teslim is not null)
            .Select(e => (e.Teslim!.TeslimTarihi.Date - e.BulunmaTarihi.Date).TotalDays).ToList();

        var yerler = esyalar.GroupBy(e => e.BulunduguYer.Trim(), StringComparer.CurrentCultureIgnoreCase)
            .Select(g => new YerSatiri(g.Key, g.Count()))
            .OrderByDescending(y => y.EsyaSayisi).ThenBy(y => y.Yer).Take(5).ToList();

        return new BuroIstatistigi
        {
            Genel = KategoriSatiri.Olustur("Toplam", esyalar, bugun),
            Kategoriler = kategoriSatirlari,
            OrtalamaTeslimGunu = teslimSureleri.Count == 0 ? null : Math.Round(teslimSureleri.Average(), 1),
            Son30GundeKaydedilen = esyalar.Count(e => e.BulunmaTarihi.Date > bugun.Date.AddDays(-30)),
            EnCokEsyaBulunanYerler = yerler,
            AcikIlan = ilanlar.Count(i => i.Durum == IlanDurumu.Acik),
            EslesenIlan = ilanlar.Count(i => i.Durum == IlanDurumu.Eslesti),
            KapananIlan = ilanlar.Count(i => i.Durum == IlanDurumu.Kapandi)
        };
    }
}

public sealed class BuroIstatistigi
{
    public KategoriSatiri Genel { get; init; } = null!;
    public IReadOnlyList<KategoriSatiri> Kategoriler { get; init; } = Array.Empty<KategoriSatiri>();
    public double? OrtalamaTeslimGunu { get; init; }
    public int Son30GundeKaydedilen { get; init; }
    public IReadOnlyList<YerSatiri> EnCokEsyaBulunanYerler { get; init; } = Array.Empty<YerSatiri>();
    public int AcikIlan { get; init; }
    public int EslesenIlan { get; init; }
    public int KapananIlan { get; init; }
}

/// <summary>Bir kategorinin (veya tüm büronun) sayıları. Özellik adları tablo sütunu olarak gösterilir.</summary>
public sealed class KategoriSatiri
{
    public string Kategori { get; init; } = "";
    public int Toplam { get; init; }
    public int Bekleyen { get; init; }
    public int SuresiDolan { get; init; }
    public int TeslimEdilen { get; init; }
    public int EldenCikarilan { get; init; }

    /// <summary>
    /// Sonuçlanan eşyaların (teslim + elden çıkarılan) yüzde kaçı sahibine ulaştı.
    /// Henüz sonuçlanan eşya yoksa boş.
    /// </summary>
    public double? SahibineUlasmaYuzdesi { get; init; }

    public static KategoriSatiri Olustur(string ad, IReadOnlyCollection<BulunanEsya> esyalar, DateTime bugun)
    {
        int teslim = esyalar.Count(e => e.Durum == EsyaDurumu.TeslimEdildi);
        int cikan = esyalar.Count(e => e.Durum == EsyaDurumu.EldenCikarildi);
        return new KategoriSatiri
        {
            Kategori = ad,
            Toplam = esyalar.Count,
            Bekleyen = esyalar.Count(e => e.Durum == EsyaDurumu.Bekliyor),
            SuresiDolan = esyalar.Count(e => e.Durum == EsyaDurumu.Bekliyor && e.SaklamaSuresiDolduMu(bugun)),
            TeslimEdilen = teslim,
            EldenCikarilan = cikan,
            SahibineUlasmaYuzdesi = teslim + cikan == 0 ? null : Math.Round(100.0 * teslim / (teslim + cikan), 1)
        };
    }
}

public sealed record YerSatiri(string Yer, int EsyaSayisi);
