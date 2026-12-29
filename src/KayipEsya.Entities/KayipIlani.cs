namespace KayipEsya.Entities;

/// <summary>Kayıp ilanının durumları. Değerler kayip_ilani.durum sütunuyla aynıdır.</summary>
public enum IlanDurumu
{
    /// <summary>Sahip eşyasını arıyor; bulunan eşyalarla karşılaştırılır.</summary>
    Acik = 1,
    /// <summary>İlan büroda bekleyen bir eşyayla eşleştirildi; sahibine haber verilir.</summary>
    Eslesti = 2,
    /// <summary>Sahip vazgeçti veya eşyasını başka yoldan buldu.</summary>
    Kapandi = 3
}

/// <summary>
/// Eşyasını kaybeden kişinin büroya bıraktığı ilan.
/// Bulunan eşyalar bu ilanla karşılaştırılır; görevli uygun eşyayı ilanla eşleştirir.
///
/// Kapsülleme: <see cref="Durum"/> ve <see cref="EslesenEsyaId"/> yalnızca
/// <see cref="Eslestir"/> ve <see cref="Kapat"/> metotlarıyla değişir.
/// </summary>
public class KayipIlani
{
    public KayipIlani(EsyaKategorisi kategori)
    {
        Kategori = kategori ?? throw new ArgumentNullException(nameof(kategori));
    }

    public int Id { get; set; }
    public string IlanNo => Id > 0 ? $"KI-{Id:0000}" : "(yeni)";

    public EsyaKategorisi Kategori { get; }
    public string EsyaAdi { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public string Renk { get; set; } = "";
    public string KaybettigiYer { get; set; } = "";
    public DateTime KayipTarihi { get; set; }

    public string SahipAdSoyad { get; set; } = "";
    public string SahipTelefon { get; set; } = "";

    /// <summary>Kimlik belgesi ilanlarında zorunlu; bulunan belgedeki numarayla karşılaştırılır.</summary>
    public string? SahipKimlikNo { get; set; }

    public int? KaydedenGorevliId { get; set; }
    public DateTime OlusturmaZamani { get; set; }

    public IlanDurumu Durum { get; private set; } = IlanDurumu.Acik;
    public int? EslesenEsyaId { get; private set; }
    public DateTime? EslesmeZamani { get; private set; }

    /// <summary>İlanı büroda bekleyen bir eşyayla eşleştirir (K10).</summary>
    public void Eslestir(BulunanEsya esya, DateTime zaman)
    {
        ArgumentNullException.ThrowIfNull(esya);
        if (Durum != IlanDurumu.Acik)
            throw new InvalidOperationException($"{IlanNo} açık değil ({DurumMetni}); eşleştirme yapılamaz.");
        if (esya.Durum != EsyaDurumu.Bekliyor)
            throw new InvalidOperationException($"{esya.TakipNo} beklemede değil ({esya.DurumMetni}); ilanla eşleştirilemez.");
        if (esya.Kategori.Id != Kategori.Id)
            throw new InvalidOperationException($"{esya.TakipNo} ({esya.Kategori.Ad}) ile {IlanNo} ({Kategori.Ad}) aynı kategoride değil.");

        EslesenEsyaId = esya.Id;
        EslesmeZamani = zaman;
        Durum = IlanDurumu.Eslesti;
    }

    /// <summary>Sahip vazgeçtiğinde açık ilanı kapatır.</summary>
    public void Kapat()
    {
        if (Durum != IlanDurumu.Acik)
            throw new InvalidOperationException($"{IlanNo} açık değil ({DurumMetni}); kapatılamaz.");
        Durum = IlanDurumu.Kapandi;
    }

    /// <summary>Yalnızca veri erişim katmanı kullanır: okunan kaydın durumunu nesneye geri yükler.</summary>
    public void DurumuGeriYukle(IlanDurumu durum, int? eslesenEsyaId, DateTime? eslesmeZamani)
    {
        Durum = durum;
        EslesenEsyaId = eslesenEsyaId;
        EslesmeZamani = eslesmeZamani;
    }

    public string DurumMetni => Durum switch
    {
        IlanDurumu.Acik => "Açık",
        IlanDurumu.Eslesti => "Eşleşti",
        IlanDurumu.Kapandi => "Kapandı",
        _ => Durum.ToString()
    };
}
