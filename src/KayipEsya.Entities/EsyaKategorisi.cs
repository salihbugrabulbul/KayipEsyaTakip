namespace KayipEsya.Entities;

/// <summary>
/// Eşya kategorilerinin ortak taban sınıfı (soyutlama + kalıtım).
///
/// Neden kalıtım? Kategoriler gerçekten farklı davranır:
///  - Her kategorinin saklama süresi farklıdır (değer veri tabanından okunur).
///  - Eşyanın sahibine teslim edilebilmesi için istenen kanıt farklıdır.
/// Form ve servis yalnızca <see cref="TeslimDogrula"/> çağrısını yapar;
/// hangi kuralın çalışacağını nesnenin gerçek türü belirler (çok biçimlilik).
/// </summary>
public abstract class EsyaKategorisi
{
    protected EsyaKategorisi(int id, string ad, int saklamaGunu)
    {
        if (saklamaGunu <= 0)
            throw new ArgumentOutOfRangeException(nameof(saklamaGunu), "Saklama süresi pozitif olmalıdır.");
        Id = id;
        Ad = ad;
        SaklamaGunu = saklamaGunu;
    }

    public int Id { get; }
    public string Ad { get; }

    /// <summary>Eşyanın sahibini bekleyeceği gün sayısı. Veri tabanındaki kategori tablosundan gelir.</summary>
    public int SaklamaGunu { get; }

    /// <summary>Veri tabanında kategoriyi sınıfa eşlemek için kullanılan sabit kod.</summary>
    public abstract string Kod { get; }

    /// <summary>Teslim ekranında görevliye gösterilen kural açıklaması.</summary>
    public abstract string TeslimSarti { get; }

    /// <summary>
    /// Teslim almak isteyen kişinin verdiği bilgilerin bu kategori için yeterli olup olmadığını denetler.
    /// Uygunsa null, değilse kullanıcıya gösterilecek açıklamayı döndürür.
    /// </summary>
    public abstract string? TeslimDogrula(BulunanEsya esya, TeslimBilgisi bilgi);

    /// <summary>Bu kategoride eşya kaydedilirken ek alan kontrolü gerekiyorsa alt sınıf ezer.</summary>
    public virtual string? KayitDogrula(BulunanEsya esya) => null;

    /// <summary>
    /// Saklama süresi dolan eşyanın hangi yollarla elden çıkarılabileceği (K9).
    /// Varsayılan: bağış veya imha. Kimlik belgeleri yalnızca ilgili kuruma iade edilir.
    /// </summary>
    public virtual IReadOnlyList<EldenCikarmaTuru> IzinVerilenCikarmaTurleri { get; } =
        new[] { EldenCikarmaTuru.Bagis, EldenCikarmaTuru.Imha };

    public override string ToString() => $"{Ad} ({SaklamaGunu} gün)";

    protected static string? TarifYeterliMi(TeslimBilgisi bilgi)
    {
        var tarif = (bilgi.EsyaTarifi ?? "").Trim();
        return tarif.Length >= 10
            ? null
            : "Teslim alan kişi eşyayı en az 10 karakterle tarif etmelidir (renk, içerik, ayırt edici işaret).";
    }
}

/// <summary>Cüzdan, çanta, şemsiye, kıyafet gibi eşyalar. Sahibi eşyayı tarif ederek alır.</summary>
public sealed class GenelKategori : EsyaKategorisi
{
    public const string KOD = "GENEL";

    public GenelKategori(int id, string ad, int saklamaGunu) : base(id, ad, saklamaGunu) { }

    public override string Kod => KOD;
    public override string TeslimSarti => "Kişi eşyayı tarif etmeli; tarif görevli tarafından kayıttaki açıklamayla karşılaştırılır.";

    public override string? TeslimDogrula(BulunanEsya esya, TeslimBilgisi bilgi) => TarifYeterliMi(bilgi);
}

/// <summary>Telefon, kulaklık, laptop gibi eşyalar. Seri numarası kayıtlıysa eşleşmesi zorunludur.</summary>
public sealed class ElektronikKategori : EsyaKategorisi
{
    public const string KOD = "ELEKTRONIK";

    public ElektronikKategori(int id, string ad, int saklamaGunu) : base(id, ad, saklamaGunu) { }

    public override string Kod => KOD;
    public override string TeslimSarti => "Kayıtta seri numarası varsa kişinin söylediği seri numarasıyla aynı olmalı; yoksa eşya tarif edilmeli.";

    public override string? TeslimDogrula(BulunanEsya esya, TeslimBilgisi bilgi)
    {
        if (string.IsNullOrWhiteSpace(esya.SeriNo))
            return TarifYeterliMi(bilgi);

        var verilen = (bilgi.SeriNo ?? "").Trim();
        if (verilen.Length == 0)
            return "Bu elektronik eşyanın seri numarası kayıtlı. Teslim için seri numarası istenmelidir.";

        return string.Equals(verilen, esya.SeriNo.Trim(), StringComparison.OrdinalIgnoreCase)
            ? null
            : "Seri numarası kayıttaki eşyayla eşleşmiyor. Eşya teslim edilmedi.";
    }
}

/// <summary>Kimlik kartı, öğrenci kartı, ehliyet gibi belgeler. Yalnızca belgenin sahibine verilir.</summary>
public sealed class KimlikBelgesiKategori : EsyaKategorisi
{
    public const string KOD = "KIMLIK";

    public KimlikBelgesiKategori(int id, string ad, int saklamaGunu) : base(id, ad, saklamaGunu) { }

    public override string Kod => KOD;
    public override string TeslimSarti => "Belge yalnızca üzerindeki T.C. kimlik numarasına sahip kişiye teslim edilir.";

    /// <summary>Kimlik belgesi bağışlanamaz veya imha edilemez; nüfus müdürlüğüne / okula iade edilir.</summary>
    public override IReadOnlyList<EldenCikarmaTuru> IzinVerilenCikarmaTurleri { get; } =
        new[] { EldenCikarmaTuru.KurumaIade };

    public override string? KayitDogrula(BulunanEsya esya) =>
        KimlikNoKontrol.Gecerli(esya.BelgeKimlikNo)
            ? null
            : "Kimlik belgesi kaydında belgedeki 11 haneli T.C. kimlik numarası girilmelidir.";

    public override string? TeslimDogrula(BulunanEsya esya, TeslimBilgisi bilgi) =>
        (bilgi.KimlikNo ?? "").Trim() == (esya.BelgeKimlikNo ?? "").Trim()
            ? null
            : "Kimlik belgesi yalnızca belgenin sahibine teslim edilir. Girilen kimlik numarası belgedekiyle aynı değil.";
}

/// <summary>Veri tabanındaki Kod değerinden doğru alt sınıfı oluşturur.</summary>
public static class KategoriFabrikasi
{
    public static EsyaKategorisi Olustur(int id, string kod, string ad, int saklamaGunu) => kod switch
    {
        GenelKategori.KOD => new GenelKategori(id, ad, saklamaGunu),
        ElektronikKategori.KOD => new ElektronikKategori(id, ad, saklamaGunu),
        KimlikBelgesiKategori.KOD => new KimlikBelgesiKategori(id, ad, saklamaGunu),
        _ => throw new ArgumentException($"Bilinmeyen kategori kodu: {kod}", nameof(kod))
    };
}
