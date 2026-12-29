using KayipEsya.Entities;

namespace KayipEsya.DAL;

/// <summary>
/// Bölüm sunucusunun bağlantı bilgileri paylaşılana kadar kullanılan, örnek kayıtlarla çalışan depo.
/// Uygulama kapanınca veriler kaybolur. SQL deposuyla aynı arayüzü uygular.
/// Kayıtları kopya olarak saklar; böylece BLL'deki bir nesne değişikliği kaydetmeden depoya yansımaz.
/// </summary>
public class BellekEsyaDeposu : IEsyaDeposu
{
    private readonly List<EsyaKategorisi> _kategoriler;
    private readonly Dictionary<int, BulunanEsya> _esyalar = new();
    private int _sonEsyaId;
    private int _sonTeslimId;

    public BellekEsyaDeposu(bool ornekVeriYukle = true)
    {
        _kategoriler = new List<EsyaKategorisi>
        {
            new GenelKategori(1, "Genel eşya", 90),
            new ElektronikKategori(2, "Elektronik", 180),
            new KimlikBelgesiKategori(3, "Kimlik / kart", 30)
        };
        if (ornekVeriYukle) OrnekVeriYukle();
    }

    public IReadOnlyList<EsyaKategorisi> KategorileriListele() => _kategoriler.AsReadOnly();

    public int Ekle(BulunanEsya esya)
    {
        esya.Id = ++_sonEsyaId;
        _esyalar[esya.Id] = Kopyala(esya);
        return esya.Id;
    }

    public BulunanEsya? Getir(int id) => _esyalar.TryGetValue(id, out var e) ? Kopyala(e) : null;

    public IReadOnlyList<BulunanEsya> Listele(EsyaFiltresi filtre)
    {
        IEnumerable<BulunanEsya> sorgu = _esyalar.Values;

        if (filtre.Id.HasValue) sorgu = sorgu.Where(e => e.Id == filtre.Id);
        if (filtre.KategoriId.HasValue) sorgu = sorgu.Where(e => e.Kategori.Id == filtre.KategoriId);
        if (filtre.Durum.HasValue) sorgu = sorgu.Where(e => e.Durum == filtre.Durum);
        if (!string.IsNullOrWhiteSpace(filtre.Metin))
        {
            var m = filtre.Metin.Trim();
            sorgu = sorgu.Where(e =>
                Icerir(e.Ad, m) || Icerir(e.Aciklama, m) || Icerir(e.Renk, m) || Icerir(e.BulunduguYer, m));
        }

        return sorgu.OrderByDescending(e => e.BulunmaTarihi).ThenByDescending(e => e.Id)
                    .Select(Kopyala).ToList();
    }

    public void Guncelle(BulunanEsya esya)
    {
        var kayitli = _esyalar.GetValueOrDefault(esya.Id)
                      ?? throw new EsZamanlilikHatasi($"{esya.TakipNo} bulunamadı.");
        if (kayitli.Durum != EsyaDurumu.Bekliyor)
            throw new EsZamanlilikHatasi($"{esya.TakipNo} artık beklemede değil ({kayitli.DurumMetni}). Değişiklik kaydedilmedi.");

        // Durum ve kaydeden bilgisi depodaki kayıttan korunur; yalnızca eşya bilgileri değişir.
        var yeni = Kopyala(esya);
        yeni.KaydedenGorevliId = kayitli.KaydedenGorevliId;
        yeni.KaydedenGorevliAdi = kayitli.KaydedenGorevliAdi;
        yeni.DurumuGeriYukle(kayitli.Durum, kayitli.Teslim, kayitli.EldenCikarma);
        _esyalar[esya.Id] = yeni;
    }

    public void TeslimKaydet(BulunanEsya esya)
    {
        if (esya.Teslim is null) throw new ArgumentException("Teslim bilgisi olmayan eşya kaydedilemez.");
        var kayitli = _esyalar.GetValueOrDefault(esya.Id)
                      ?? throw new EsZamanlilikHatasi($"{esya.TakipNo} bulunamadı.");
        if (kayitli.Durum != EsyaDurumu.Bekliyor)
            throw new EsZamanlilikHatasi($"{esya.TakipNo} artık beklemede değil ({kayitli.DurumMetni}). Teslim kaydedilmedi.");

        esya.Teslim.Id = ++_sonTeslimId;
        _esyalar[esya.Id] = Kopyala(esya);
    }

    public void EldenCikarmaKaydet(BulunanEsya esya)
    {
        var kayitli = _esyalar.GetValueOrDefault(esya.Id)
                      ?? throw new EsZamanlilikHatasi($"{esya.TakipNo} bulunamadı.");
        if (kayitli.Durum != EsyaDurumu.Bekliyor)
            throw new EsZamanlilikHatasi($"{esya.TakipNo} artık beklemede değil ({kayitli.DurumMetni}).");

        _esyalar[esya.Id] = Kopyala(esya);
    }

    private static bool Icerir(string? alan, string metin) =>
        alan?.Contains(metin, StringComparison.CurrentCultureIgnoreCase) == true;

    private static BulunanEsya Kopyala(BulunanEsya k)
    {
        var y = new BulunanEsya(k.Kategori)
        {
            Id = k.Id, Ad = k.Ad, Aciklama = k.Aciklama, Renk = k.Renk, BulunduguYer = k.BulunduguYer,
            BulanKisi = k.BulanKisi, BulunmaTarihi = k.BulunmaTarihi, SeriNo = k.SeriNo, BelgeKimlikNo = k.BelgeKimlikNo,
            KaydedenGorevliId = k.KaydedenGorevliId, KaydedenGorevliAdi = k.KaydedenGorevliAdi
        };
        y.DurumuGeriYukle(k.Durum, k.Teslim, k.EldenCikarma);
        return y;
    }

    private void OrnekVeriYukle()
    {
        var bugun = DateTime.Today;
        BulunanEsya Yeni(int katId, string ad, string aciklama, string renk, string yer, string bulan, int kacGunOnce,
                         string? seri = null, string? kimlik = null) =>
            new(_kategoriler.First(k => k.Id == katId))
            {
                Ad = ad, Aciklama = aciklama, Renk = renk, BulunduguYer = yer, BulanKisi = bulan,
                BulunmaTarihi = bugun.AddDays(-kacGunOnce), SeriNo = seri, BelgeKimlikNo = kimlik,
                KaydedenGorevliId = 2, KaydedenGorevliAdi = "Murat Çelik"
            };

        Ekle(Yeni(1, "Cüzdan", "Deri cüzdan, içinde kütüphane kartı ve 50 TL var", "Kahverengi", "Merkez kütüphane 2. kat", "Güvenlik - A. Yıldız", 3));
        Ekle(Yeni(2, "Kablosuz kulaklık", "Şarj kutusunda çizik var", "Beyaz", "Mühendislik amfi 3", "Öğr. Gör. M. Kaya", 10, seri: "GX7K2LP9Q1"));
        Ekle(Yeni(3, "Öğrenci kimlik kartı", "Fen Fakültesi öğrenci kartı", "Mavi", "Yemekhane girişi", "Kantin görevlisi", 5, kimlik: "12345678950"));
        Ekle(Yeni(1, "Şemsiye", "Katlanır, sapı kırık", "Siyah", "Rektörlük önü", "Bilinmiyor", 120));
        Ekle(Yeni(1, "Sırt çantası", "İçinde iki defter ve kalem kutusu", "Lacivert", "Spor salonu soyunma odası", "Salon görevlisi", 1));

        // SQL örnek verisiyle aynı: biri teslim edilmiş, biri elden çıkarılmış iki eşya.
        var termos = Yeni(1, "Termos", "Paslanmaz çelik, üzerinde çıkartma var", "Yeşil", "Kütüphane çalışma salonu", "Güvenlik - A. Yıldız", 20);
        Ekle(termos);
        termos.DurumuGeriYukle(EsyaDurumu.TeslimEdildi,
            new TeslimKaydi(termos.Id, "Zeynep Arslan", "34567890124", "05321112233", bugun.AddDays(-18), 2, "Murat Çelik") { Id = ++_sonTeslimId },
            null);
        _esyalar[termos.Id] = Kopyala(termos);

        var atki = Yeni(1, "Atkı", "Yün, çizgili", "Kırmızı", "Otobüs durağı", "Bilinmiyor", 200);
        Ekle(atki);
        atki.DurumuGeriYukle(EsyaDurumu.EldenCikarildi, null,
            new EldenCikarmaKaydi(bugun.AddDays(-100), EldenCikarmaTuru.Bagis, "Kızılay giysi bağış kutusuna verildi.", 1, "Selin Aydın"));
        _esyalar[atki.Id] = Kopyala(atki);
    }
}
