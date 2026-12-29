namespace KayipEsya.Entities;

/// <summary>
/// Bir eşyanın sahibine teslim edildiğini belgeleyen kayıt.
/// Bir eşyanın en fazla bir teslim kaydı olur (teslim_kaydi.esya_id UNIQUE).
/// </summary>
public class TeslimKaydi
{
    public TeslimKaydi(int esyaId, string adSoyad, string kimlikNo, string telefon, DateTime teslimTarihi,
                       int? teslimEdenGorevliId = null, string? teslimEdenGorevliAdi = null)
    {
        EsyaId = esyaId;
        AdSoyad = adSoyad;
        KimlikNo = kimlikNo;
        Telefon = telefon;
        TeslimTarihi = teslimTarihi;
        TeslimEdenGorevliId = teslimEdenGorevliId;
        TeslimEdenGorevliAdi = teslimEdenGorevliAdi;
    }

    public int Id { get; set; }
    public int EsyaId { get; }
    public string AdSoyad { get; }
    public string KimlikNo { get; }
    public string Telefon { get; }
    public DateTime TeslimTarihi { get; }
    public int? TeslimEdenGorevliId { get; }

    /// <summary>Ekranda göstermek için; veri tabanından okunurken doldurulur.</summary>
    public string? TeslimEdenGorevliAdi { get; }
}
