using MySqlConnector;

namespace KayipEsya.DAL;

/// <summary>
/// Bölüm MySQL sunucusunun bağlantı ayarları. Üç MySQL deposu da aynı nesneyi kullanır.
/// Bağlantı dizesi yalnızca bellekte oluşturulur; hiçbir dosyaya yazılmaz.
/// </summary>
public sealed class MySqlBaglantisi
{
    private readonly string _baglantiDizesi;

    public MySqlBaglantisi(string sunucu, uint port, string veritabani, string kullanici, string parola,
                           MySqlSslMode sslModu = MySqlSslMode.VerifyFull)
    {
        var ayar = new MySqlConnectionStringBuilder
        {
            Server = sunucu,
            Port = port,
            Database = veritabani,
            UserID = kullanici,
            Password = parola,
            SslMode = sslModu,
            ConnectionTimeout = 5,
            DefaultCommandTimeout = 5
        };
        _baglantiDizesi = ayar.ConnectionString;
    }

    /// <summary>Açık bir bağlantı döndürür. Çağıran taraf using ile kapatmalıdır.</summary>
    public MySqlConnection Ac()
    {
        var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        return baglanti;
    }

    /// <summary>Sunucuya bağlanmayı dener; bağlanamazsa MySqlException fırlatır.</summary>
    public void Sina()
    {
        using var baglanti = Ac();
    }
}

/// <summary>MySqlDataReader'dan NULL olabilecek sütunları okumak için kısa yardımcılar.</summary>
internal static class OkuyucuUzantilari
{
    public static string? MetinVeyaNull(this MySqlDataReader o, string sutun)
    {
        int i = o.GetOrdinal(sutun);
        return o.IsDBNull(i) ? null : o.GetString(i).Trim();
    }

    public static int? SayiVeyaNull(this MySqlDataReader o, string sutun)
    {
        int i = o.GetOrdinal(sutun);
        return o.IsDBNull(i) ? null : Convert.ToInt32(o.GetValue(i));
    }

    public static DateTime? TarihVeyaNull(this MySqlDataReader o, string sutun)
    {
        int i = o.GetOrdinal(sutun);
        return o.IsDBNull(i) ? null : o.GetDateTime(i);
    }

    public static int Sayi(this MySqlDataReader o, string sutun) => Convert.ToInt32(o.GetValue(o.GetOrdinal(sutun)));
    public static string Metin(this MySqlDataReader o, string sutun) => o.GetString(o.GetOrdinal(sutun));
    public static DateTime Tarih(this MySqlDataReader o, string sutun) => o.GetDateTime(o.GetOrdinal(sutun));

    public static object DegerVeyaNull(object? deger) => deger ?? DBNull.Value;
}
