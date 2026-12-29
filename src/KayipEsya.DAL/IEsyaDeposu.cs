using KayipEsya.Entities;

namespace KayipEsya.DAL;

/// <summary>
/// Veri erişiminin sunduğu işlemler (soyutlama).
/// BLL yalnızca bu arayüzü bilir; verinin bellekte mi MySQL'de mi tutulduğunu bilmez.
/// </summary>
public interface IEsyaDeposu
{
    IReadOnlyList<EsyaKategorisi> KategorileriListele();

    /// <summary>Yeni eşyayı kaydeder ve verilen Id'yi döndürür.</summary>
    int Ekle(BulunanEsya esya);

    BulunanEsya? Getir(int id);

    /// <summary>
    /// Bekleyen eşyanın bilgilerini (kategori dahil) günceller. Durum, teslim ve elden çıkarma bilgisine dokunmaz.
    /// Eşya bu arada beklemeden çıktıysa <see cref="EsZamanlilikHatasi"/> fırlatır.
    /// </summary>
    void Guncelle(BulunanEsya esya);

    IReadOnlyList<BulunanEsya> Listele(EsyaFiltresi filtre);

    /// <summary>
    /// Teslim kaydını ekler ve eşyanın durumunu "Teslim edildi" yapar (tek işlem / transaction).
    /// Kayıt bu arada başka biri tarafından değiştirildiyse <see cref="EsZamanlilikHatasi"/> fırlatır.
    /// </summary>
    void TeslimKaydet(BulunanEsya esya);

    /// <summary>Eşyayı "Elden çıkarıldı" olarak kaydeder. Kayıt beklemede değilse <see cref="EsZamanlilikHatasi"/>.</summary>
    void EldenCikarmaKaydet(BulunanEsya esya);
}

public class EsyaFiltresi
{
    /// <summary>Ad, açıklama, renk veya bulunduğu yerde aranacak metin.</summary>
    public string? Metin { get; set; }
    public int? Id { get; set; }
    public int? KategoriId { get; set; }
    public EsyaDurumu? Durum { get; set; }
}

/// <summary>Kaydedilmek istenen durum geçişi, kaydın veri tabanındaki güncel durumuyla uyuşmadığında fırlatılır.</summary>
public class EsZamanlilikHatasi : Exception
{
    public EsZamanlilikHatasi(string mesaj) : base(mesaj) { }
}
