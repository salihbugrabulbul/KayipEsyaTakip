namespace KayipEsya.Entities;

/// <summary>
/// Kayıp eşya bürosuna teslim edilen (bulunan) bir eşya.
///
/// Kapsülleme: <see cref="Durum"/>, <see cref="Teslim"/> ve <see cref="EldenCikarma"/>
/// dışarıdan atanamaz. Durum yalnızca <see cref="TeslimEt"/> ve <see cref="EldenCikar"/>
/// metotlarıyla, kurallara uyulduğunda değişir.
/// </summary>
public class BulunanEsya
{
    public BulunanEsya(EsyaKategorisi kategori)
    {
        Kategori = kategori ?? throw new ArgumentNullException(nameof(kategori));
    }

    public int Id { get; set; }

    /// <summary>Görevlinin ve sahibin kullandığı takip numarası, ör. KE-0007.</summary>
    public string TakipNo => Id > 0 ? $"KE-{Id:0000}" : "(yeni)";

    /// <summary>Sınıflar arası ilişki: her eşya bir kategoriye aittir (kategori 1 - N esya).</summary>
    public EsyaKategorisi Kategori { get; }

    public string Ad { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public string Renk { get; set; } = "";
    public string BulunduguYer { get; set; } = "";
    public string BulanKisi { get; set; } = "";
    public DateTime BulunmaTarihi { get; set; }

    /// <summary>Elektronik eşyalarda varsa seri numarası. Ekranlarda gizli tutulur, teslimde doğrulanır.</summary>
    public string? SeriNo { get; set; }

    /// <summary>Kimlik belgelerinde belgenin üzerindeki T.C. kimlik numarası.</summary>
    public string? BelgeKimlikNo { get; set; }

    /// <summary>Eşyayı kaydeden görevli. Servis, oturumdaki görevliyi atar.</summary>
    public int? KaydedenGorevliId { get; set; }

    /// <summary>Ekranda göstermek için; veri tabanından okunurken doldurulur.</summary>
    public string? KaydedenGorevliAdi { get; set; }

    public EsyaDurumu Durum { get; private set; } = EsyaDurumu.Bekliyor;
    public TeslimKaydi? Teslim { get; private set; }
    public EldenCikarmaKaydi? EldenCikarma { get; private set; }

    public DateTime SaklamaBitisTarihi => BulunmaTarihi.Date.AddDays(Kategori.SaklamaGunu);

    public bool SaklamaSuresiDolduMu(DateTime bugun) => bugun.Date > SaklamaBitisTarihi;

    /// <summary>Eşyayı sahibine teslim eder. Yalnızca bekleyen eşya teslim edilebilir.</summary>
    public void TeslimEt(TeslimKaydi kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        if (Durum != EsyaDurumu.Bekliyor)
            throw new InvalidOperationException(DurumMesaji("teslim edilemez"));
        if (kayit.EsyaId != Id)
            throw new InvalidOperationException("Teslim kaydı başka bir eşyaya ait.");

        Teslim = kayit;
        Durum = EsyaDurumu.TeslimEdildi;
    }

    /// <summary>
    /// Saklama süresi dolan ve sahibi çıkmayan eşyayı elden çıkarır.
    /// Süre dolmadan veya kategorinin izin vermediği bir türle bu işlem yapılamaz.
    /// </summary>
    public void EldenCikar(EldenCikarmaKaydi kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        if (Durum != EsyaDurumu.Bekliyor)
            throw new InvalidOperationException(DurumMesaji("elden çıkarılamaz"));
        if (!SaklamaSuresiDolduMu(kayit.Tarih))
            throw new InvalidOperationException(
                $"{TakipNo} için saklama süresi {SaklamaBitisTarihi:dd.MM.yyyy} tarihinde doluyor. Bu tarihten önce elden çıkarılamaz.");
        if (!Kategori.IzinVerilenCikarmaTurleri.Contains(kayit.Tur))
            throw new InvalidOperationException(
                $"{Kategori.Ad} kategorisindeki eşyalar '{kayit.Tur.Metin()}' yoluyla elden çıkarılamaz. " +
                $"İzin verilenler: {string.Join(", ", Kategori.IzinVerilenCikarmaTurleri.Select(t => t.Metin()))}.");

        EldenCikarma = kayit;
        Durum = EsyaDurumu.EldenCikarildi;
    }

    /// <summary>
    /// Yalnızca veri erişim katmanı kullanır: veri tabanından okunan kaydın durumunu nesneye geri yükler.
    /// İş kurallarını atlamak için kullanılmamalıdır.
    /// </summary>
    public void DurumuGeriYukle(EsyaDurumu durum, TeslimKaydi? teslim, EldenCikarmaKaydi? eldenCikarma)
    {
        Durum = durum;
        Teslim = teslim;
        EldenCikarma = eldenCikarma;
    }

    public string DurumMetni => Durum switch
    {
        EsyaDurumu.Bekliyor => "Bekliyor",
        EsyaDurumu.TeslimEdildi => "Teslim edildi",
        EsyaDurumu.EldenCikarildi => "Elden çıkarıldı",
        _ => Durum.ToString()
    };

    private string DurumMesaji(string islem) => Durum switch
    {
        EsyaDurumu.TeslimEdildi => $"{TakipNo} daha önce {Teslim?.AdSoyad} adlı kişiye teslim edildi; tekrar {islem}.",
        EsyaDurumu.EldenCikarildi => $"{TakipNo} {EldenCikarma?.Tarih:dd.MM.yyyy} tarihinde elden çıkarıldı; {islem}.",
        _ => $"{TakipNo} bu durumda {islem}."
    };
}
