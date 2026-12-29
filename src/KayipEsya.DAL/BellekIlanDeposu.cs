using KayipEsya.Entities;

namespace KayipEsya.DAL;

/// <summary>Örnek veriyle çalışırken kullanılan, bellekteki kayıp ilanları.</summary>
public class BellekIlanDeposu : IIlanDeposu
{
    private readonly Dictionary<int, KayipIlani> _ilanlar = new();
    private readonly IReadOnlyList<EsyaKategorisi> _kategoriler;
    private int _sonId;

    public BellekIlanDeposu(IEsyaDeposu esyaDeposu, bool ornekVeriYukle = true)
    {
        _kategoriler = esyaDeposu.KategorileriListele();
        if (ornekVeriYukle) OrnekVeriYukle();
    }

    public int Ekle(KayipIlani ilan)
    {
        ilan.Id = ++_sonId;
        _ilanlar[ilan.Id] = Kopyala(ilan);
        return ilan.Id;
    }

    public KayipIlani? Getir(int id) => _ilanlar.TryGetValue(id, out var i) ? Kopyala(i) : null;

    public IReadOnlyList<KayipIlani> Listele(IlanDurumu? durum) =>
        _ilanlar.Values.Where(i => durum is null || i.Durum == durum)
                .OrderByDescending(i => i.OlusturmaZamani).ThenByDescending(i => i.Id)
                .Select(Kopyala).ToList();

    public void Guncelle(KayipIlani ilan)
    {
        var kayitli = _ilanlar.GetValueOrDefault(ilan.Id) ?? throw new EsZamanlilikHatasi($"{ilan.IlanNo} bulunamadı.");
        if (kayitli.Durum != IlanDurumu.Acik)
            throw new EsZamanlilikHatasi($"{ilan.IlanNo} artık açık değil. Değişiklik kaydedilmedi.");

        var yeni = Kopyala(ilan);
        yeni.KaydedenGorevliId = kayitli.KaydedenGorevliId;
        yeni.OlusturmaZamani = kayitli.OlusturmaZamani;
        yeni.DurumuGeriYukle(kayitli.Durum, kayitli.EslesenEsyaId, kayitli.EslesmeZamani);
        _ilanlar[ilan.Id] = yeni;
    }

    public KayipIlani? EsyayaBagliIlan(int esyaId)
    {
        var ilan = _ilanlar.Values.FirstOrDefault(i => i.EslesenEsyaId == esyaId);
        return ilan is null ? null : Kopyala(ilan);
    }

    public void EslesmeKaydet(KayipIlani ilan)
    {
        var kayitli = _ilanlar.GetValueOrDefault(ilan.Id) ?? throw new EsZamanlilikHatasi($"{ilan.IlanNo} bulunamadı.");
        if (kayitli.Durum != IlanDurumu.Acik)
            throw new EsZamanlilikHatasi($"{ilan.IlanNo} artık açık değil. Eşleştirme kaydedilmedi.");
        if (_ilanlar.Values.Any(i => i.Id != ilan.Id && i.EslesenEsyaId == ilan.EslesenEsyaId))
            throw new EsZamanlilikHatasi("Bu eşya başka bir ilanla eşleştirilmiş. Eşleştirme kaydedilmedi.");
        _ilanlar[ilan.Id] = Kopyala(ilan);
    }

    public void KapatmaKaydet(KayipIlani ilan)
    {
        var kayitli = _ilanlar.GetValueOrDefault(ilan.Id) ?? throw new EsZamanlilikHatasi($"{ilan.IlanNo} bulunamadı.");
        if (kayitli.Durum != IlanDurumu.Acik)
            throw new EsZamanlilikHatasi($"{ilan.IlanNo} artık açık değil.");
        _ilanlar[ilan.Id] = Kopyala(ilan);
    }

    private static KayipIlani Kopyala(KayipIlani k)
    {
        var y = new KayipIlani(k.Kategori)
        {
            Id = k.Id, EsyaAdi = k.EsyaAdi, Aciklama = k.Aciklama, Renk = k.Renk, KaybettigiYer = k.KaybettigiYer,
            KayipTarihi = k.KayipTarihi, SahipAdSoyad = k.SahipAdSoyad, SahipTelefon = k.SahipTelefon,
            SahipKimlikNo = k.SahipKimlikNo, KaydedenGorevliId = k.KaydedenGorevliId, OlusturmaZamani = k.OlusturmaZamani
        };
        y.DurumuGeriYukle(k.Durum, k.EslesenEsyaId, k.EslesmeZamani);
        return y;
    }

    private void OrnekVeriYukle()
    {
        var bugun = DateTime.Today;
        KayipIlani Yeni(int katId, string ad, string aciklama, string renk, string yer, int kacGunOnce,
                        string sahip, string tel, string? kimlik = null) =>
            new(_kategoriler.First(k => k.Id == katId))
            {
                EsyaAdi = ad, Aciklama = aciklama, Renk = renk, KaybettigiYer = yer,
                KayipTarihi = bugun.AddDays(-kacGunOnce), SahipAdSoyad = sahip, SahipTelefon = tel,
                SahipKimlikNo = kimlik, KaydedenGorevliId = 2, OlusturmaZamani = bugun.AddDays(-kacGunOnce + 1)
            };

        // Örnek eşyalarla eşleşebilecek ilanlar: cüzdan, öğrenci kartı. Üçüncüsünün karşılığı yok.
        Ekle(Yeni(1, "Kahverengi cüzdan", "Deri, içinde kütüphane kartım var", "Kahverengi", "Kütüphane", 4,
                  "Ayşe Demir", "05321112233"));
        Ekle(Yeni(3, "Öğrenci kartı", "Fen Fakültesi kartı", "Mavi", "Yemekhane", 6,
                  "Can Yılmaz", "05334445566", kimlik: "12345678950"));
        Ekle(Yeni(2, "Akıllı saat", "Siyah kordonlu", "Siyah", "Spor salonu", 2,
                  "Deniz Koç", "05427778899"));
    }
}
