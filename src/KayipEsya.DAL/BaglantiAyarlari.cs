using System.Text.Json;

namespace KayipEsya.DAL;

/// <summary>
/// Bölüm MySQL sunucusuna bağlanmak için gereken, parola dışındaki bilgiler.
/// Parola hiçbir dosyada tutulmaz; her açılışta bağlantı ekranında girilir.
/// </summary>
public sealed class BaglantiBilgisi
{
    public string Sunucu { get; set; } = "";
    public uint Port { get; set; } = 3306;
    public string Veritabani { get; set; } = "";
    public string Kullanici { get; set; } = "";
}

/// <summary>
/// Bağlantı ekranının alanlarını, uygulama klasöründeki yerel baglanti.json dosyasından doldurur.
/// baglanti.json .gitignore'dadır; depoda yalnızca değerleri boş baglanti.ornek.json bulunur.
/// </summary>
public static class BaglantiAyarlari
{
    public const string DosyaAdi = "baglanti.json";

    /// <summary>Dosya varsa içindeki değerleri, yoksa boş bir bilgi nesnesi döndürür.</summary>
    public static BaglantiBilgisi Oku()
    {
        var yol = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        if (!File.Exists(yol)) return new BaglantiBilgisi();

        try
        {
            return JsonSerializer.Deserialize<BaglantiBilgisi>(File.ReadAllText(yol)) ?? new BaglantiBilgisi();
        }
        catch (JsonException)
        {
            // Bozuk dosya uygulamayı durdurmasın; alanlar boş gelir, kullanıcı elle girer.
            return new BaglantiBilgisi();
        }
    }
}
