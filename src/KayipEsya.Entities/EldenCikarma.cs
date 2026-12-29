namespace KayipEsya.Entities;

/// <summary>Saklama süresi dolan eşyanın ne yapıldığı. Değerler esya.elden_cikarma_turu sütunuyla aynıdır.</summary>
public enum EldenCikarmaTuru
{
    Bagis = 1,
    Imha = 2,
    KurumaIade = 3
}

public static class EldenCikarmaTuruMetni
{
    public static string Metin(this EldenCikarmaTuru tur) => tur switch
    {
        EldenCikarmaTuru.Bagis => "Bağış",
        EldenCikarmaTuru.Imha => "İmha",
        EldenCikarmaTuru.KurumaIade => "İlgili kuruma iade",
        _ => tur.ToString()
    };
}

/// <summary>Bir eşyanın elden çıkarıldığını belgeleyen bilgi: ne zaman, nasıl, neden, kim tarafından.</summary>
public class EldenCikarmaKaydi
{
    public EldenCikarmaKaydi(DateTime tarih, EldenCikarmaTuru tur, string aciklama, int? gorevliId, string? gorevliAdi = null)
    {
        Tarih = tarih.Date;
        Tur = tur;
        Aciklama = aciklama;
        GorevliId = gorevliId;
        GorevliAdi = gorevliAdi;
    }

    public DateTime Tarih { get; }
    public EldenCikarmaTuru Tur { get; }
    public string Aciklama { get; }
    public int? GorevliId { get; }

    /// <summary>Ekranda göstermek için; veri tabanından okunurken doldurulur.</summary>
    public string? GorevliAdi { get; }
}
