namespace KayipEsya.Entities;

/// <summary>Görevlinin yetki düzeyi. Değerler gorevli.rol sütunuyla aynıdır.</summary>
public enum GorevliRolu
{
    Gorevli = 1,
    Yonetici = 2
}

/// <summary>
/// Uygulamaya giriş yapan büro çalışanı.
/// Hangi eşyayı kimin kaydettiği, teslim ettiği veya elden çıkardığı bu sınıfın Id'siyle tutulur.
/// </summary>
public class Gorevli
{
    public Gorevli(int id, string kullaniciAdi, string adSoyad, GorevliRolu rol)
    {
        Id = id;
        KullaniciAdi = kullaniciAdi;
        AdSoyad = adSoyad;
        Rol = rol;
    }

    public int Id { get; }
    public string KullaniciAdi { get; }
    public string AdSoyad { get; }
    public GorevliRolu Rol { get; }

    /// <summary>Elden çıkarma geri alınamayan bir işlem olduğu için yalnızca yönetici yapabilir (K7).</summary>
    public bool EldenCikarabilirMi => Rol == GorevliRolu.Yonetici;

    public string RolMetni => Rol == GorevliRolu.Yonetici ? "Yönetici" : "Görevli";

    public override string ToString() => $"{AdSoyad} ({RolMetni})";
}

/// <summary>
/// Giriş kontrolü için veri tabanından okunan hesap bilgisi.
/// Parolanın kendisi hiçbir yerde tutulmaz; yalnızca tuzlu özeti (PBKDF2) saklanır.
/// </summary>
public class GorevliHesabi
{
    public GorevliHesabi(Gorevli gorevli, byte[] parolaOzeti, byte[] tuz, bool aktif)
    {
        Gorevli = gorevli;
        ParolaOzeti = parolaOzeti;
        Tuz = tuz;
        Aktif = aktif;
    }

    public Gorevli Gorevli { get; }
    public byte[] ParolaOzeti { get; }
    public byte[] Tuz { get; }
    public bool Aktif { get; }
}
