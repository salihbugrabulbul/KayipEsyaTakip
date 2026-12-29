namespace KayipEsya.Entities;

/// <summary>
/// Eşyayı almaya gelen kişinin teslim ekranında girdiği bilgiler.
/// Henüz doğrulanmamış girdidir; doğrulama BLL'de ve kategoride yapılır.
/// </summary>
public class TeslimBilgisi
{
    public string AdSoyad { get; set; } = "";
    public string KimlikNo { get; set; } = "";
    public string Telefon { get; set; } = "";

    /// <summary>Kişinin eşyayı kendi sözleriyle tarif etmesi (rengi, içindekiler, işaretler...).</summary>
    public string EsyaTarifi { get; set; } = "";

    /// <summary>Elektronik eşyalarda kişinin söylediği seri numarası.</summary>
    public string SeriNo { get; set; } = "";
}
