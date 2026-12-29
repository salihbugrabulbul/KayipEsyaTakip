namespace KayipEsya.BLL;

/// <summary>Servis işlemlerinin forma döndürdüğü sonuç: başarılı mı, kullanıcıya ne gösterilecek.</summary>
public class IslemSonucu
{
    private IslemSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }

    public bool Basarili { get; }
    public string Mesaj { get; }

    public static IslemSonucu Basari(string mesaj) => new(true, mesaj);
    public static IslemSonucu Hata(string mesaj) => new(false, mesaj);

    public override string ToString() => (Basarili ? "BAŞARILI: " : "REDDEDİLDİ: ") + Mesaj;
}
