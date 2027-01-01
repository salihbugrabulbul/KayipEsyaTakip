using MySqlConnector;

namespace KayipEsya.DAL;

/// <summary>
/// Bölüm MySQL sunucusunun bağlantı ayarları. Üç MySQL deposu da aynı nesneyi kullanır.
/// Bağlantı dizesi yalnızca bellekte oluşturulur; hiçbir dosyaya yazılmaz.
/// </summary>
public sealed class MySqlBaglantisi
{
    private readonly string _baglantiDizesi;

    /// <summary>Bu bağlantının kullandığı SSL modu.</summary>
    public MySqlSslMode SslModu { get; }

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
            CharacterSet = "utf8mb4",
            ConnectionTimeout = 5,
            DefaultCommandTimeout = 5
        };
        _baglantiDizesi = ayar.ConnectionString;
        SslModu = sslModu;
    }

    /// <summary>
    /// Önce sertifikayı tam doğrulayarak (VerifyFull) bağlanmayı dener. Sunucunun sertifikası doğrulanamıyorsa
    /// (laboratuvar sunucularında sık görülen kendinden imzalı sertifika) yine şifreli ama sertifikası
    /// doğrulanmayan bağlantıya (Required) geçer. Şifresiz bağlantıya hiçbir zaman düşmez.
    /// Parola hatası veya sunucuya ulaşamama gibi durumlarda ikinci deneme yapılmaz, hata olduğu gibi fırlatılır.
    /// </summary>
    public static MySqlBaglantisi Kur(string sunucu, uint port, string veritabani, string kullanici, string parola)
    {
        var tam = new MySqlBaglantisi(sunucu, port, veritabani, kullanici, parola, MySqlSslMode.VerifyFull);
        try
        {
            tam.Sina();
            return tam;
        }
        catch (Exception ex) when (SertifikaHatasiMi(ex))
        {
            var sifreli = new MySqlBaglantisi(sunucu, port, veritabani, kullanici, parola, MySqlSslMode.Required);
            sifreli.Sina();
            return sifreli;
        }
    }

    private static bool SertifikaHatasiMi(Exception ex)
    {
        // Sertifika doğrulanamayınca MySqlConnector "UnableToConnectToHost" fırlatır, asıl sebep iç istisnadadır.
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is System.Security.Authentication.AuthenticationException) return true;
            if (e is MySqlException { ErrorCode: MySqlErrorCode.AccessDenied }) return false;
        }
        return false;
    }

    /// <summary>Bağlantı hatasını kullanıcıya gösterilecek kısa bir Türkçe açıklamaya çevirir.</summary>
    public static string HataAciklamasi(Exception ex) =>
        $"{AnaAciklama(ex)}\n(Ayrıntı: {ex.GetBaseException().Message})";

    private static string AnaAciklama(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is not MySqlException m) continue;
            switch (m.ErrorCode)
            {
                case MySqlErrorCode.AccessDenied:
                    return "Kullanıcı adı veya parola kabul edilmedi (Access denied). Kullanıcı adı öğrenci numaranız olmalı. " +
                           "Parola doğruysa hesabınızın açık olduğunu hocanıza sorun.";
                case MySqlErrorCode.UnableToConnectToHost:
                    return "Sunucuya ulaşılamadı. Fakülte dışındaysanız VPN açık mı? Sunucu adresi ve port doğru mu?";
                case MySqlErrorCode.DatabaseAccessDenied:
                case MySqlErrorCode.UnknownDatabase:
                    return "Bu veritabanı bulunamadı veya erişim izniniz yok. Veritabanı adını kontrol edin.";
            }
        }
        return "Bağlanılamadı.";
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
