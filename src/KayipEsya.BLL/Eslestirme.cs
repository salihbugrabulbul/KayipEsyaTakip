using System.Globalization;
using KayipEsya.Entities;

namespace KayipEsya.BLL;

/// <summary>
/// Bir kayıp ilanı ile bulunan bir eşyanın benzerliğini puanlayan kural (arayüz + çok biçimlilik).
/// <see cref="Eslestirici"/> bütün kuralları aynı şekilde çağırır; her kural kendi ölçütüne bakar.
/// Yeni bir ölçüt eklemek için bu arayüzü uygulayan bir sınıf yazıp listeye eklemek yeterlidir.
/// </summary>
public interface IEslesmeKurali
{
    /// <summary>Puan katkısı ve gerekçe; kural bu çift için puan vermiyorsa null.</summary>
    EslesmeKatkisi? Puanla(KayipIlani ilan, BulunanEsya esya);
}

public sealed record EslesmeKatkisi(int Puan, string Gerekce);

/// <summary>İlan ile eşyanın adı/açıklaması ortak kelime içeriyorsa puan verir.</summary>
public sealed class AdBenzerligiKurali : IEslesmeKurali
{
    public EslesmeKatkisi? Puanla(KayipIlani ilan, BulunanEsya esya)
    {
        var ortakAd = Metin.OrtakKelimeler(ilan.EsyaAdi, esya.Ad);
        if (ortakAd.Count > 0)
            return new EslesmeKatkisi(40, $"Ad benzer: {string.Join(", ", ortakAd)}");

        var ortakTum = Metin.OrtakKelimeler(ilan.EsyaAdi + " " + ilan.Aciklama, esya.Ad + " " + esya.Aciklama);
        return ortakTum.Count > 0
            ? new EslesmeKatkisi(20, $"Açıklamada ortak kelime: {string.Join(", ", ortakTum.Take(3))}")
            : null;
    }
}

public sealed class RenkKurali : IEslesmeKurali
{
    public EslesmeKatkisi? Puanla(KayipIlani ilan, BulunanEsya esya) =>
        Metin.OrtakKelimeler(ilan.Renk, esya.Renk).Count > 0
            ? new EslesmeKatkisi(20, $"Renk aynı: {esya.Renk}")
            : null;
}

public sealed class YerKurali : IEslesmeKurali
{
    public EslesmeKatkisi? Puanla(KayipIlani ilan, BulunanEsya esya)
    {
        var ortak = Metin.OrtakKelimeler(ilan.KaybettigiYer, esya.BulunduguYer);
        return ortak.Count > 0 ? new EslesmeKatkisi(15, $"Yer benzer: {string.Join(", ", ortak)}") : null;
    }
}

/// <summary>Eşya kayıptan kısa süre sonra bulunduysa puan verir.</summary>
public sealed class TarihYakinligiKurali : IEslesmeKurali
{
    public EslesmeKatkisi? Puanla(KayipIlani ilan, BulunanEsya esya)
    {
        var gun = (esya.BulunmaTarihi.Date - ilan.KayipTarihi.Date).TotalDays;
        if (gun <= 3) return new EslesmeKatkisi(25, "Kayıptan sonraki 3 gün içinde bulunmuş");
        if (gun <= 14) return new EslesmeKatkisi(10, "Kayıptan sonraki 2 hafta içinde bulunmuş");
        return null;
    }
}

/// <summary>Kimlik belgesinde belgedeki numara ilan sahibininkiyle aynıysa neredeyse kesin eşleşmedir.</summary>
public sealed class KimlikNoKurali : IEslesmeKurali
{
    public EslesmeKatkisi? Puanla(KayipIlani ilan, BulunanEsya esya) =>
        !string.IsNullOrWhiteSpace(ilan.SahipKimlikNo) && ilan.SahipKimlikNo == esya.BelgeKimlikNo
            ? new EslesmeKatkisi(100, "Belgedeki kimlik numarası ilan sahibininkiyle aynı")
            : null;
}

/// <summary>Bir ilan-eşya çiftinin toplam puanı ve gerekçeleri.</summary>
public sealed class EslesmeAdayi
{
    public EslesmeAdayi(KayipIlani ilan, BulunanEsya esya, IReadOnlyList<EslesmeKatkisi> katkilar)
    {
        Ilan = ilan;
        Esya = esya;
        Katkilar = katkilar;
    }

    public KayipIlani Ilan { get; }
    public BulunanEsya Esya { get; }
    public IReadOnlyList<EslesmeKatkisi> Katkilar { get; }
    public int Puan => Math.Min(100, Katkilar.Sum(k => k.Puan));
    public string Gerekceler => string.Join("; ", Katkilar.Select(k => k.Gerekce));
}

/// <summary>
/// İlanları ve eşyaları karşılaştırıp aday listesi üretir.
/// Ön koşullar (K11): aynı kategori, eşya "Bekliyor", eşya kayıp tarihinden en fazla 1 gün önce bulunmuş olabilir;
/// ilanda ve belgede kimlik numarası varsa ikisi aynı olmalıdır (başkasının kartı aday gösterilmez).
/// </summary>
public class Eslestirici
{
    /// <summary>Bu puanın altındaki çiftler aday olarak gösterilmez.</summary>
    public const int EnDusukPuan = 35;

    private readonly IReadOnlyList<IEslesmeKurali> _kurallar;

    public Eslestirici() : this(new IEslesmeKurali[]
    {
        new AdBenzerligiKurali(), new RenkKurali(), new YerKurali(), new TarihYakinligiKurali(), new KimlikNoKurali()
    })
    { }

    public Eslestirici(IReadOnlyList<IEslesmeKurali> kurallar)
    {
        _kurallar = kurallar;
    }

    public EslesmeAdayi? Karsilastir(KayipIlani ilan, BulunanEsya esya)
    {
        if (ilan.Kategori.Id != esya.Kategori.Id) return null;
        if (esya.Durum != EsyaDurumu.Bekliyor) return null;
        if (esya.BulunmaTarihi.Date < ilan.KayipTarihi.Date.AddDays(-1)) return null; // kaybolmadan önce bulunamaz
        if (!string.IsNullOrWhiteSpace(ilan.SahipKimlikNo) && !string.IsNullOrWhiteSpace(esya.BelgeKimlikNo)
            && ilan.SahipKimlikNo != esya.BelgeKimlikNo) return null;               // başka birinin belgesi

        var katkilar = _kurallar.Select(k => k.Puanla(ilan, esya)).OfType<EslesmeKatkisi>().ToList();
        var aday = new EslesmeAdayi(ilan, esya, katkilar);
        return aday.Puan >= EnDusukPuan ? aday : null;
    }

    public IReadOnlyList<EslesmeAdayi> AdaylariBul(KayipIlani ilan, IEnumerable<BulunanEsya> esyalar) =>
        esyalar.Select(e => Karsilastir(ilan, e)).OfType<EslesmeAdayi>()
               .OrderByDescending(a => a.Puan).ThenBy(a => a.Esya.Id).ToList();

    public IReadOnlyList<EslesmeAdayi> AdaylariBul(BulunanEsya esya, IEnumerable<KayipIlani> ilanlar) =>
        ilanlar.Select(i => Karsilastir(i, esya)).OfType<EslesmeAdayi>()
               .OrderByDescending(a => a.Puan).ThenBy(a => a.Ilan.Id).ToList();
}

/// <summary>Türkçe metinleri karşılaştırmak için kelimelere ayırır ("Cüzdanım" ile "cüzdan" eşleşir).</summary>
internal static class Metin
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly HashSet<string> Anlamsiz = new() { "ile", "icin", "var", "bir", "olan", "icinde", "cok", "ama" };

    /// <summary>Metni (sade, özgün) kelime çiftlerine ayırır. Karşılaştırma sade hâlle, gösterim özgün hâlle yapılır.</summary>
    public static IReadOnlyList<(string Sade, string Ozgun)> Kelimeler(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return Array.Empty<(string, string)>();
        var kucuk = metin.ToLower(Tr);
        var ozgunler = new string(kucuk.Select(c => char.IsLetterOrDigit(c) ? c : ' ').ToArray())
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return ozgunler.Select(o => (Sade: new string(o.Select(Sadelestir).ToArray()), Ozgun: o))
                       .Where(k => k.Sade.Length >= 3 && !Anlamsiz.Contains(k.Sade))
                       .DistinctBy(k => k.Sade).ToList();
    }

    public static IReadOnlyList<string> OrtakKelimeler(string? a, string? b)
    {
        var bKelimeleri = Kelimeler(b);
        return Kelimeler(a).Where(x => bKelimeleri.Any(y => Benzer(x.Sade, y.Sade))).Select(x => x.Ozgun).ToList();
    }

    /// <summary>Aynı kelime ya da biri diğerinin başı (en az 4 harf): "cuzdan" ~ "cuzdanim".</summary>
    private static bool Benzer(string x, string y) =>
        x == y || (Math.Min(x.Length, y.Length) >= 4 && (x.StartsWith(y) || y.StartsWith(x)));

    private static char Sadelestir(char c) => c switch
    {
        'ı' => 'i', 'ğ' => 'g', 'ü' => 'u', 'ş' => 's', 'ö' => 'o', 'ç' => 'c', 'â' => 'a', 'î' => 'i', 'û' => 'u',
        _ => char.IsLetterOrDigit(c) ? c : ' '
    };
}
