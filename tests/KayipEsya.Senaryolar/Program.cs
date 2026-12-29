using KayipEsya.BLL;
using KayipEsya.DAL;
using KayipEsya.Entities;

// Kullanım senaryolarını BLL + bellek depoları üzerinde çalıştırır ve sonuçlarını yazdırır.
// Tarih sabittir; böylece saklama süresi senaryoları her gün aynı sonucu verir.
// MySQL bağlandıktan sonra aynı senaryolar uygulama ekranlarından da denenmelidir (docs/senaryolar.md).

var bugun = new DateTime(2026, 12, 20, 10, 0, 0);
var yonetici = new Gorevli(1, "yonetici", "Selin Aydın", GorevliRolu.Yonetici);
var gorevli = new Gorevli(2, "gorevli", "Murat Çelik", GorevliRolu.Gorevli);
int basarili = 0, hatali = 0;

void Senaryo(string baslik, Action govde)
{
    Console.WriteLine();
    Console.WriteLine("== " + baslik);
    try { govde(); }
    catch (Exception ex) { Kontrol(false, "Beklenmeyen hata: " + ex.Message); }
}

void Kontrol(bool kosul, string aciklama)
{
    Console.WriteLine((kosul ? "  [OK]   " : "  [HATA] ") + aciklama);
    if (kosul) basarili++; else hatali++;
}

void Yaz(IslemSonucu s) => Console.WriteLine("  " + s);

// Boş depolarla kurulum. "oturum" verilmezse yönetici giriş yapmış sayılır.
(EsyaServisi s, IlanServisi ilan, DepoSeti depo, List<EsyaKategorisi> kat) Kur(Gorevli? oturum = null)
{
    var depo = DepoSeti.Bellek(ornekVeriYukle: false);
    var g = oturum ?? yonetici;
    var s = new EsyaServisi(depo.Esya, depo.Ilan, g, () => bugun);
    var i = new IlanServisi(depo.Ilan, depo.Esya, g, () => bugun);
    return (s, i, depo, s.KategorileriGetir().ToList());
}

BulunanEsya Esya(EsyaKategorisi k, string ad, int kacGunOnce, string? seri = null, string? kimlik = null,
                 string renk = "Siyah", string yer = "Kütüphane", string aciklama = "Senaryo kaydı") =>
    new(k)
    {
        Ad = ad, Aciklama = aciklama, Renk = renk, BulunduguYer = yer, BulanKisi = "Görevli",
        BulunmaTarihi = bugun.AddDays(-kacGunOnce), SeriNo = seri, BelgeKimlikNo = kimlik
    };

KayipIlani Ilan(EsyaKategorisi k, string ad, int kacGunOnce, string renk = "Siyah", string yer = "Kütüphane",
                string sahip = "Ayşe Demir", string tel = "0532 111 22 33", string? kimlik = null) =>
    new(k)
    {
        EsyaAdi = ad, Aciklama = "", Renk = renk, KaybettigiYer = yer, KayipTarihi = bugun.AddDays(-kacGunOnce),
        SahipAdSoyad = sahip, SahipTelefon = tel, SahipKimlikNo = kimlik
    };

TeslimBilgisi Kisi(string kimlik = "23456789012", string tarif = "Kahverengi deri, içinde kütüphane kartı", string seri = "") =>
    new() { AdSoyad = "Ayşe Demir", KimlikNo = kimlik, Telefon = "0532 111 22 33", EsyaTarifi = tarif, SeriNo = seri };

const string Aciklama = "Kızılay bağış kutusuna teslim edildi.";

Senaryo("S1 - Yeni bir cüzdan kaydedilir ve listede bekleyen olarak görünür", () =>
{
    var (s, _, _, k) = Kur(gorevli);
    var e = Esya(k[0], "Cüzdan", 2);
    var sonuc = s.EsyaKaydet(e);
    Yaz(sonuc);
    Kontrol(sonuc.Basarili, "Kayıt başarılı");
    Kontrol(e.TakipNo == "KE-0001", "Takip numarası KE-0001 verildi");
    var liste = s.Ara("cüzdan");
    Kontrol(liste.Count == 1 && liste[0].Durum == EsyaDurumu.Bekliyor, "Aramada 1 kayıt, durumu Bekliyor");
    Kontrol(liste[0].KaydedenGorevliAdi == "Murat Çelik", "Kaydeden görevli olarak oturumdaki kişi tutuldu");
});

Senaryo("S2 - Adı boş eşya kaydedilmek istenir", () =>
{
    var (s, _, _, k) = Kur();
    var sonuc = s.EsyaKaydet(Esya(k[0], "   ", 1));
    Yaz(sonuc);
    Kontrol(!sonuc.Basarili, "Kayıt reddedildi");
    Kontrol(s.Ara(null).Count == 0, "Depoda kayıt oluşmadı");
});

Senaryo("S3 - Gelecek tarihli ve kimlik numarası eksik kayıtlar", () =>
{
    var (s, _, _, k) = Kur();
    var r1 = s.EsyaKaydet(Esya(k[0], "Şemsiye", -1));
    Yaz(r1);
    Kontrol(!r1.Basarili, "Yarın tarihli kayıt reddedildi");
    var r2 = s.EsyaKaydet(Esya(k[2], "Öğrenci kartı", 1, kimlik: "123"));
    Yaz(r2);
    Kontrol(!r2.Basarili, "Kimlik no'su 11 hane olmayan kimlik belgesi reddedildi");
    Kontrol(s.Ara(null).Count == 0, "Depoda kayıt oluşmadı");
});

Senaryo("S4 - Kimlik kartı belgedeki kişiden başkasına teslim edilmek istenir", () =>
{
    var (s, _, _, k) = Kur();
    var e = Esya(k[2], "Öğrenci kartı", 3, kimlik: "12345678950");
    s.EsyaKaydet(e);
    var sonuc = s.TeslimEt(e.Id, Kisi(kimlik: "23456789012"));
    Yaz(sonuc);
    Kontrol(!sonuc.Basarili, "Teslim reddedildi");
    var guncel = s.Getir(e.Id)!;
    Kontrol(guncel.Durum == EsyaDurumu.Bekliyor && guncel.Teslim is null, "Depodaki durum Bekliyor kaldı, teslim kaydı yok");
});

Senaryo("S5 - Kimlik kartı sahibine teslim edilir, sonra ikinci kez teslim denenir", () =>
{
    var (s, _, _, k) = Kur(gorevli);
    var e = Esya(k[2], "Öğrenci kartı", 3, kimlik: "12345678950");
    s.EsyaKaydet(e);
    var ilk = s.TeslimEt(e.Id, Kisi(kimlik: "12345678950"));
    Yaz(ilk);
    Kontrol(ilk.Basarili, "İlk teslim başarılı");
    var guncel = s.Getir(e.Id)!;
    Kontrol(guncel.Durum == EsyaDurumu.TeslimEdildi, "Durum Teslim edildi");
    Kontrol(guncel.Teslim!.TeslimEdenGorevliAdi == "Murat Çelik", "Teslim eden görevli kaydedildi");

    var ikinci = s.TeslimEt(e.Id, new TeslimBilgisi
        { AdSoyad = "Mehmet Kaya", KimlikNo = "12345678950", Telefon = "05551234567" });
    Yaz(ikinci);
    Kontrol(!ikinci.Basarili, "İkinci teslim reddedildi");
    Kontrol(s.Getir(e.Id)!.Teslim!.AdSoyad == "Ayşe Demir", "İlk teslim alan kişi değişmedi");
});

Senaryo("S6 - Seri numarası kayıtlı kulaklık yanlış, sonra doğru seri numarasıyla istenir", () =>
{
    var (s, _, _, k) = Kur();
    var e = Esya(k[1], "Kablosuz kulaklık", 5, seri: "GX7K2LP9Q1");
    s.EsyaKaydet(e);
    var yanlis = s.TeslimEt(e.Id, Kisi(seri: "AAAA111111"));
    Yaz(yanlis);
    Kontrol(!yanlis.Basarili && s.Getir(e.Id)!.Durum == EsyaDurumu.Bekliyor, "Yanlış seri no reddedildi, durum Bekliyor");
    var dogru = s.TeslimEt(e.Id, Kisi(seri: "gx7k2lp9q1"));
    Yaz(dogru);
    Kontrol(dogru.Basarili && s.Getir(e.Id)!.Durum == EsyaDurumu.TeslimEdildi, "Doğru seri no (büyük/küçük harf farkı önemsiz) ile teslim edildi");
});

Senaryo("S7 - Genel eşya kısa tarifle istenir, eksik bilgiyle istenir", () =>
{
    var (s, _, _, k) = Kur();
    var e = Esya(k[0], "Cüzdan", 2);
    s.EsyaKaydet(e);
    var kisa = s.TeslimEt(e.Id, Kisi(tarif: "siyah"));
    Yaz(kisa);
    Kontrol(!kisa.Basarili, "10 karakterden kısa tarif reddedildi");
    var eksikTel = s.TeslimEt(e.Id, new TeslimBilgisi
        { AdSoyad = "Ali Veli", KimlikNo = "23456789012", Telefon = "123", EsyaTarifi = "Kahverengi deri cüzdan" });
    Yaz(eksikTel);
    Kontrol(!eksikTel.Basarili, "Geçersiz telefonla teslim reddedildi");
    Kontrol(s.Getir(e.Id)!.Durum == EsyaDurumu.Bekliyor, "Durum Bekliyor kaldı");
});

Senaryo("S8 - Saklama süresi dolmamış ve dolmuş eşyalar elden çıkarılmak istenir", () =>
{
    var (s, _, _, k) = Kur();                       // Genel kategori: 90 gün
    var yeni = Esya(k[0], "Sırt çantası", 10);
    var eski = Esya(k[0], "Şemsiye", 120);
    s.EsyaKaydet(yeni);
    s.EsyaKaydet(eski);

    Kontrol(s.SuresiDolanlar().Select(x => x.Id).SequenceEqual(new[] { eski.Id }), "Süresi dolanlar listesinde yalnızca şemsiye var");

    var r1 = s.EldenCikar(yeni.Id, EldenCikarmaTuru.Bagis, Aciklama);
    Yaz(r1);
    Kontrol(!r1.Basarili && s.Getir(yeni.Id)!.Durum == EsyaDurumu.Bekliyor, "10 günlük eşya elden çıkarılamadı");

    var r2 = s.EldenCikar(eski.Id, EldenCikarmaTuru.Bagis, Aciklama);
    Yaz(r2);
    var guncel = s.Getir(eski.Id)!;
    Kontrol(r2.Basarili && guncel.Durum == EsyaDurumu.EldenCikarildi, "120 günlük eşya elden çıkarıldı");
    Kontrol(guncel.EldenCikarma?.Tur == EldenCikarmaTuru.Bagis && guncel.EldenCikarma.GorevliAdi == "Selin Aydın",
        "Elden çıkarma türü ve yapan yönetici kaydedildi");

    var r3 = s.TeslimEt(eski.Id, Kisi(tarif: "Siyah katlanır şemsiye, sapı kırık"));
    Yaz(r3);
    Kontrol(!r3.Basarili, "Elden çıkarılan eşya teslim edilemedi");
});

Senaryo("S9 - Takip numarası, metin, kategori ve durumla arama (uygulamanın örnek kayıtları)", () =>
{
    var depo = DepoSeti.Bellek();
    var s = new EsyaServisi(depo.Esya, depo.Ilan, yonetici, () => bugun);
    Kontrol(s.Ara("KE-0002").Single().Ad == "Kablosuz kulaklık", "KE-0002 ile kulaklık bulundu");
    Kontrol(s.Ara("ke2").Count == 1, "ke2 yazımı da takip numarası olarak tanındı");
    Kontrol(s.Ara("çanta").Single().Ad == "Sırt çantası", "'çanta' metni sırt çantasını buldu");
    Kontrol(s.Ara(null, kategoriId: 1).Count == 5, "Genel eşya kategorisinde 5 kayıt");
    Kontrol(s.Ara(null, durum: EsyaDurumu.TeslimEdildi).Single().Ad == "Termos", "Teslim edilmiş tek kayıt termos");
});

Senaryo("S10 - Görevli girişi: doğru parola, yanlış parola, olmayan kullanıcı", () =>
{
    var giris = new GirisServisi(new BellekGorevliDeposu());
    var r1 = giris.GirisYap("yonetici", "Yonetici123", out var g1);
    Yaz(r1);
    Kontrol(r1.Basarili && g1?.Rol == GorevliRolu.Yonetici, "Doğru parola ile yönetici girişi yapıldı");
    var r2 = giris.GirisYap("yonetici", "yanlis", out var g2);
    Yaz(r2);
    var r3 = giris.GirisYap("boyle-biri-yok", "Yonetici123", out _);
    Yaz(r3);
    Kontrol(!r2.Basarili && g2 is null, "Yanlış parola reddedildi");
    Kontrol(!r3.Basarili && r3.Mesaj == r2.Mesaj, "Olmayan kullanıcıda da aynı mesaj verildi (hangisinin yanlış olduğu söylenmez)");
    Kontrol(giris.GirisYap("GOREVLI", "Gorevli123", out var g4).Basarili && g4?.Rol == GorevliRolu.Gorevli,
        "Kullanıcı adı büyük harfle yazılsa da görevli girişi yapıldı");
});

Senaryo("S11 - Görevli rolündeki kullanıcı elden çıkarma yapamaz, yönetici yapabilir", () =>
{
    var depo = DepoSeti.Bellek(ornekVeriYukle: false);
    var sGorevli = new EsyaServisi(depo.Esya, depo.Ilan, gorevli, () => bugun);
    var sYonetici = new EsyaServisi(depo.Esya, depo.Ilan, yonetici, () => bugun);
    var k = sGorevli.KategorileriGetir();
    var e = Esya(k[0], "Şemsiye", 120);
    sGorevli.EsyaKaydet(e);

    var r1 = sGorevli.EldenCikar(e.Id, EldenCikarmaTuru.Bagis, Aciklama);
    Yaz(r1);
    Kontrol(!r1.Basarili && sGorevli.Getir(e.Id)!.Durum == EsyaDurumu.Bekliyor, "Görevli reddedildi, durum Bekliyor");
    var r2 = sYonetici.EldenCikar(e.Id, EldenCikarmaTuru.Bagis, Aciklama);
    Yaz(r2);
    Kontrol(r2.Basarili, "Yönetici elden çıkardı");
});

Senaryo("S12 - Elden çıkarma türü ve açıklaması: kimlik belgesi yalnızca kuruma iade edilir", () =>
{
    var (s, _, _, k) = Kur();                       // Kimlik kategorisi: 30 gün
    var e = Esya(k[2], "Öğrenci kartı", 45, kimlik: "12345678950");
    s.EsyaKaydet(e);

    var r1 = s.EldenCikar(e.Id, EldenCikarmaTuru.Imha, "Kırık kart, imha edildi.");
    Yaz(r1);
    Kontrol(!r1.Basarili, "Kimlik belgesinin imhası reddedildi");
    var r2 = s.EldenCikar(e.Id, EldenCikarmaTuru.KurumaIade, "kısa");
    Yaz(r2);
    Kontrol(!r2.Basarili, "10 karakterden kısa açıklama reddedildi");
    Kontrol(s.Getir(e.Id)!.Durum == EsyaDurumu.Bekliyor, "Durum Bekliyor kaldı");
    var r3 = s.EldenCikar(e.Id, EldenCikarmaTuru.KurumaIade, "Öğrenci işleri daire başkanlığına teslim edildi.");
    Yaz(r3);
    Kontrol(r3.Basarili && s.Getir(e.Id)!.EldenCikarma!.Tur == EldenCikarmaTuru.KurumaIade, "Kuruma iade kabul edildi");
});

Senaryo("S13 - Kayıp ilanı kaydı: eksik telefon, kimliksiz kimlik ilanı, geçerli ilan", () =>
{
    var (_, i, _, k) = Kur(gorevli);
    var r1 = i.IlanKaydet(Ilan(k[0], "Cüzdan", 1, tel: "123"));
    Yaz(r1);
    Kontrol(!r1.Basarili, "Telefonu eksik ilan reddedildi");
    var r2 = i.IlanKaydet(Ilan(k[2], "Öğrenci kartı", 1));
    Yaz(r2);
    Kontrol(!r2.Basarili, "Sahibinin T.C. no'su olmayan kimlik ilanı reddedildi");
    var r3 = i.IlanKaydet(Ilan(k[0], "Cüzdan", 1));
    Yaz(r3);
    Kontrol(r3.Basarili && i.Listele(IlanDurumu.Acik).Count == 1, "Geçerli ilan açık olarak kaydedildi");
});

Senaryo("S14 - İlan ile bulunan eşya eşleştirilir; aynı eşya ikinci ilana bağlanamaz", () =>
{
    var (s, i, _, k) = Kur();
    var cuzdan = Esya(k[0], "Deri cüzdan", 2, renk: "Kahverengi", yer: "Merkez kütüphane");
    var eskiCuzdan = Esya(k[0], "Cüzdan", 30, renk: "Kahverengi", yer: "Merkez kütüphane"); // kayıptan önce bulunmuş
    var kulaklik = Esya(k[1], "Kulaklık", 2, renk: "Kahverengi", yer: "Merkez kütüphane"); // farklı kategori
    s.EsyaKaydet(cuzdan); s.EsyaKaydet(eskiCuzdan); s.EsyaKaydet(kulaklik);

    var ilan = Ilan(k[0], "Kahverengi cüzdanım", 3, renk: "kahverengi", yer: "Kütüphane");
    i.IlanKaydet(ilan);
    var adaylar = i.AdaylariGetir(ilan.Id);
    foreach (var a in adaylar) Console.WriteLine($"  Aday {a.Esya.TakipNo} puan {a.Puan}: {a.Gerekceler}");
    Kontrol(adaylar.Count == 1 && adaylar[0].Esya.Id == cuzdan.Id, "Yalnızca kayıptan sonra bulunan cüzdan aday (kulaklık ve eski cüzdan değil)");
    Kontrol(adaylar[0].Puan >= 80, "Ad, renk, yer ve tarih uyumuyla yüksek puan");

    var r1 = i.Eslestir(ilan.Id, cuzdan.Id);
    Yaz(r1);
    Kontrol(r1.Basarili && i.Getir(ilan.Id)!.Durum == IlanDurumu.Eslesti, "İlan eşleşti");

    var ikinciIlan = Ilan(k[0], "Cüzdan", 3, sahip: "Ali Veli", tel: "05551112233");
    i.IlanKaydet(ikinciIlan);
    Kontrol(i.AdaylariGetir(ikinciIlan.Id).All(a => a.Esya.Id != cuzdan.Id), "Eşleşmiş cüzdan ikinci ilanın adayları arasında yok");
    var r2 = i.Eslestir(ikinciIlan.Id, cuzdan.Id);
    Yaz(r2);
    Kontrol(!r2.Basarili && i.Getir(ikinciIlan.Id)!.Durum == IlanDurumu.Acik, "İkinci ilanla eşleştirme reddedildi, ilan açık kaldı");
    Kontrol(!i.Eslestir(ilan.Id, eskiCuzdan.Id).Basarili, "Eşleşmiş ilan başka bir eşyayla eşleştirilemedi");
});

Senaryo("S15 - Yeni eşya kaydedilince benzeyen açık ilanlar önerilir; eşleşmiş eşya elden çıkarılamaz", () =>
{
    var (s, i, _, k) = Kur();
    var kart = Ilan(k[2], "Öğrenci kartı", 40, renk: "Mavi", yer: "Yemekhane", sahip: "Can Yılmaz", kimlik: "12345678950");
    i.IlanKaydet(kart);
    var baskaKart = Ilan(k[2], "Öğrenci kartı", 40, renk: "Mavi", yer: "Yemekhane", sahip: "Ece Er", kimlik: "34567890124");
    i.IlanKaydet(baskaKart);

    var e = Esya(k[2], "Öğrenci kimlik kartı", 39, kimlik: "12345678950", renk: "Mavi", yer: "Yemekhane girişi");
    s.EsyaKaydet(e);
    var oneriler = i.EsyaIcinAcikIlanlar(e.Id);
    foreach (var a in oneriler) Console.WriteLine($"  Öneri {a.Ilan.IlanNo} puan {a.Puan}: {a.Gerekceler}");
    Kontrol(oneriler.Count == 1 && oneriler[0].Ilan.Id == kart.Id, "Yalnızca kimlik numarası tutan ilan önerildi");
    Kontrol(oneriler.All(a => a.Ilan.Id != baskaKart.Id), "Kimlik numarası farklı olan ilan (başkasının kartı) önerilmedi");

    Yaz(i.Eslestir(kart.Id, e.Id));
    var r = s.EldenCikar(e.Id, EldenCikarmaTuru.KurumaIade, "Öğrenci işlerine teslim edildi.");
    Yaz(r);
    Kontrol(!r.Basarili && s.Getir(e.Id)!.Durum == EsyaDurumu.Bekliyor, "Süresi dolmuş olsa da sahibi bulunan eşya elden çıkarılamadı");
    Kontrol(i.EsyaIcinAcikIlanlar(e.Id).Count == 0, "Eşleşmiş eşya için artık öneri yapılmıyor");
});

Senaryo("S16 - İstatistikler (uygulamanın örnek kayıtları)", () =>
{
    var depo = DepoSeti.Bellek();
    var ist = new IstatistikServisi(depo.Esya, depo.Ilan).Hesapla();
    Console.WriteLine($"  Toplam {ist.Genel.Toplam}, bekleyen {ist.Genel.Bekleyen}, teslim {ist.Genel.TeslimEdilen}, " +
                      $"elden çıkan {ist.Genel.EldenCikarilan}, süresi dolan {ist.Genel.SuresiDolan}, " +
                      $"sahibine ulaşma %{ist.Genel.SahibineUlasmaYuzdesi}, ort. teslim {ist.OrtalamaTeslimGunu} gün");
    Kontrol(ist.Genel.Toplam == 7 && ist.Genel.Bekleyen == 5, "7 eşya, 5'i bekliyor");
    Kontrol(ist.Genel.TeslimEdilen == 1 && ist.Genel.EldenCikarilan == 1 && ist.Genel.SahibineUlasmaYuzdesi == 50,
        "1 teslim, 1 elden çıkarma: sahibine ulaşma %50");
    Kontrol(ist.Genel.SuresiDolan == 1, "Süresi dolan 1 eşya (şemsiye)");
    Kontrol(ist.OrtalamaTeslimGunu == 2, "Termos bulunduktan 2 gün sonra teslim edilmiş");
    Kontrol(ist.Kategoriler.Sum(x => x.Toplam) == 7 && ist.Kategoriler.Count == 3, "Kategori satırlarının toplamı genel toplamla aynı");
    Kontrol(ist.AcikIlan == 3 && ist.EslesenIlan == 0, "3 açık ilan, eşleşen yok");
});

Senaryo("S17 - Bekleyen eşya düzenlenir; teslim edilmiş eşya ve ilanlı eşyanın kategorisi değiştirilemez", () =>
{
    var (s, i, _, k) = Kur();
    var e = Esya(k[0], "Cüzdn", 2);
    s.EsyaKaydet(e);
    var duzeltilmis = new BulunanEsya(k[0]) { Id = e.Id, Ad = "Cüzdan", Aciklama = "Deri", Renk = "Kahverengi", BulunduguYer = "Kütüphane", BulunmaTarihi = e.BulunmaTarihi };
    var r1 = s.EsyaGuncelle(duzeltilmis);
    Yaz(r1);
    var guncel = s.Getir(e.Id)!;
    Kontrol(r1.Basarili && guncel.Ad == "Cüzdan" && guncel.Renk == "Kahverengi" && guncel.KaydedenGorevliAdi == "Selin Aydın",
        "Ad ve renk düzeltildi, kaydeden bilgisi korundu");
    var bos = new BulunanEsya(k[0]) { Id = e.Id, Ad = "", BulunduguYer = "Kütüphane", BulunmaTarihi = e.BulunmaTarihi };
    Kontrol(!s.EsyaGuncelle(bos).Basarili && s.Getir(e.Id)!.Ad == "Cüzdan", "Adı boşaltan düzenleme reddedildi, kayıt değişmedi");

    var ilan = Ilan(k[0], "Cüzdan", 3, renk: "Kahverengi"); i.IlanKaydet(ilan); i.Eslestir(ilan.Id, e.Id);
    var katDegisti = new BulunanEsya(k[1]) { Id = e.Id, Ad = "Cüzdan", BulunduguYer = "Kütüphane", BulunmaTarihi = e.BulunmaTarihi };
    var r2 = s.EsyaGuncelle(katDegisti);
    Yaz(r2);
    Kontrol(!r2.Basarili && s.Getir(e.Id)!.Kategori.Id == k[0].Id, "İlanla eşleşmiş eşyanın kategorisi değiştirilemedi");

    var kart = Esya(k[2], "Öğrenci kartı", 3, kimlik: "12345678950");
    s.EsyaKaydet(kart);
    s.TeslimEt(kart.Id, Kisi(kimlik: "12345678950"));
    var r3 = s.EsyaGuncelle(new BulunanEsya(k[2]) { Id = kart.Id, Ad = "Kart", BulunduguYer = "X", BulunmaTarihi = kart.BulunmaTarihi, BelgeKimlikNo = "12345678950" });
    Yaz(r3);
    Kontrol(!r3.Basarili && s.Getir(kart.Id)!.Ad == "Öğrenci kartı", "Teslim edilmiş eşya düzenlenemedi");
});

Senaryo("S18 - Açık ilan düzenlenir; eşleşmiş ilan düzenlenemez", () =>
{
    var (s, i, _, k) = Kur();
    var ilan = Ilan(k[0], "Cüzdan", 3, tel: "05551112233");
    i.IlanKaydet(ilan);
    var duzelt = Ilan(k[0], "Kahverengi cüzdan", 3, tel: "0555 999 88 77"); duzelt.Id = ilan.Id;
    var r1 = i.IlanGuncelle(duzelt);
    Yaz(r1);
    var guncel = i.Getir(ilan.Id)!;
    Kontrol(r1.Basarili && guncel.EsyaAdi == "Kahverengi cüzdan" && guncel.SahipTelefon == "05559998877" && guncel.Durum == IlanDurumu.Acik,
        "Eşya adı ve telefon düzeltildi, ilan açık kaldı");

    var e = Esya(k[0], "Cüzdan", 2); s.EsyaKaydet(e); i.Eslestir(ilan.Id, e.Id);
    var r2 = i.IlanGuncelle(duzelt);
    Yaz(r2);
    Kontrol(!r2.Basarili, "Eşleşmiş ilan düzenlenemedi");
});

Senaryo("S19 - Yönetici görevli ekler; görevli ekleyemez; kurallara uymayan hesaplar reddedilir", () =>
{
    var depo = new BellekGorevliDeposu();
    var gy = new GorevliServisi(depo, yonetici);
    var gg = new GorevliServisi(depo, gorevli);

    var r1 = gg.GorevliEkle("ali.veli", "Ali Veli", GorevliRolu.Gorevli, "Parola123", "Parola123");
    Yaz(r1);
    Kontrol(!r1.Basarili, "Görevli rolündeki kullanıcı hesap ekleyemedi");
    Kontrol(!gy.GorevliEkle("gorevli", "Başka Biri", GorevliRolu.Gorevli, "Parola123", "Parola123").Basarili, "Alınmış kullanıcı adı reddedildi");
    Kontrol(!gy.GorevliEkle("ayşe", "Ayşe", GorevliRolu.Gorevli, "Parola123", "Parola123").Basarili, "Türkçe karakterli kullanıcı adı reddedildi");
    var zayif = gy.GorevliEkle("ali.veli", "Ali Veli", GorevliRolu.Gorevli, "parola", "parola");
    Yaz(zayif);
    Kontrol(!zayif.Basarili, "8 karakterden kısa / rakamsız parola reddedildi");
    Kontrol(!gy.GorevliEkle("ali.veli", "Ali Veli", GorevliRolu.Gorevli, "Parola123", "Parola124").Basarili, "Tekrarı tutmayan parola reddedildi");

    var r2 = gy.GorevliEkle("Ali.Veli", "Ali Veli", GorevliRolu.Gorevli, "Parola123", "Parola123");
    Yaz(r2);
    Kontrol(r2.Basarili && depo.Listele().Count == 3, "Yönetici yeni görevli ekledi (kullanıcı adı küçük harfe çevrildi)");
    Kontrol(new GirisServisi(depo).GirisYap("ali.veli", "Parola123", out var yeni).Basarili && yeni!.AdSoyad == "Ali Veli",
        "Yeni görevli kendi parolasıyla giriş yaptı");
});

Senaryo("S20 - Hesap pasife alınır: kendini ve son yöneticiyi pasife alamaz, pasif hesap giriş yapamaz", () =>
{
    var depo = new BellekGorevliDeposu();
    var gy = new GorevliServisi(depo, yonetici);
    var r1 = gy.AktiflikDegistir(yonetici.Id, false);
    Yaz(r1);
    Kontrol(!r1.Basarili, "Yönetici kendini pasife alamadı");

    var r2 = gy.AktiflikDegistir(gorevli.Id, false);
    Yaz(r2);
    var giris = new GirisServisi(depo);
    Kontrol(r2.Basarili && !giris.GirisYap("gorevli", "Gorevli123", out _).Basarili, "Pasife alınan görevli giriş yapamadı");
    Kontrol(gy.AktiflikDegistir(gorevli.Id, true).Basarili && giris.GirisYap("gorevli", "Gorevli123", out _).Basarili,
        "Yeniden aktif edilen görevli giriş yaptı");

    gy.GorevliEkle("ikinci", "İkinci Yönetici", GorevliRolu.Yonetici, "Parola123", "Parola123");
    var ikinci = depo.KullaniciAdiylaGetir("ikinci")!.Gorevli;
    var gIkinci = new GorevliServisi(depo, ikinci);
    Kontrol(gIkinci.AktiflikDegistir(yonetici.Id, false).Basarili, "İki yönetici varken biri diğerini pasife aldı");
    Kontrol(!new GorevliServisi(depo, ikinci).AktiflikDegistir(ikinci.Id, false).Basarili, "Son aktif yönetici kendini pasife alamadı");
});

Senaryo("S21 - Görevli kendi parolasını değiştirir", () =>
{
    var depo = new BellekGorevliDeposu();
    var g = new GorevliServisi(depo, gorevli);
    var r1 = g.ParolaDegistir("yanlis", "YeniParola9", "YeniParola9");
    Yaz(r1);
    Kontrol(!r1.Basarili, "Eski parola yanlışken değiştirilemedi");
    Kontrol(!g.ParolaDegistir("Gorevli123", "Gorevli123", "Gorevli123").Basarili, "Eskisiyle aynı yeni parola reddedildi");
    var r2 = g.ParolaDegistir("Gorevli123", "YeniParola9", "YeniParola9");
    Yaz(r2);
    var giris = new GirisServisi(depo);
    Kontrol(r2.Basarili && giris.GirisYap("gorevli", "YeniParola9", out _).Basarili && !giris.GirisYap("gorevli", "Gorevli123", out _).Basarili,
        "Yeni parolayla giriş yapıldı, eski parola artık geçmiyor");
});

Senaryo("S22 - Ziyaretçi giriş yapmadan kayıp ilanı bırakır; görevli ilanı listede görür", () =>
{
    var (_, i, depo, k) = Kur(gorevli);
    var z = new ZiyaretciServisi(depo.Ilan, depo.Esya, () => bugun);
    var eksik = z.IlanBirak(Ilan(k[0], "", 1));
    Kontrol(!eksik.Basarili, "Eşya adı boş ilan reddedildi");
    var ilan = Ilan(k[0], "Siyah cüzdan", 1, tel: "0532 777 66 55");
    var r = z.IlanBirak(ilan);
    Yaz(r);
    Kontrol(r.Basarili && r.Mesaj.Contains("KI-0001"), "İlan alındı, ilan numarası KI-0001 verildi");
    var gorulen = i.Listele(IlanDurumu.Acik).Single();
    Kontrol(gorulen.KaydedenGorevliId is null && gorulen.SahipTelefon == "05327776655", "Görevli ilanı açık listede görüyor; kaydeden: ziyaretçi");
});

Senaryo("S23 - Aynı telefonla en fazla 3 açık ilan bırakılabilir", () =>
{
    var (_, _, depo, k) = Kur();
    var z = new ZiyaretciServisi(depo.Ilan, depo.Esya, () => bugun);
    for (int n = 1; n <= 3; n++) z.IlanBirak(Ilan(k[0], "Eşya " + n, 1, tel: "05551112233"));
    var r = z.IlanBirak(Ilan(k[0], "Dördüncü", 1, tel: "0555 111 22 33"));
    Yaz(r);
    Kontrol(!r.Basarili && depo.Ilan.Listele(null).Count == 3, "Dördüncü ilan reddedildi");
    Kontrol(z.IlanBirak(Ilan(k[0], "Başka kişi", 1, tel: "05559998877")).Basarili, "Başka telefonla ilan kabul edildi");
});

Senaryo("S24 - Ziyaretçi ilanını sorgular: yanlış telefon, açık, eşleşti, teslim edildi", () =>
{
    var (s, i, depo, k) = Kur();
    var z = new ZiyaretciServisi(depo.Ilan, depo.Esya, () => bugun);
    var ilan = Ilan(k[0], "Kahverengi cüzdan", 3, renk: "Kahverengi", tel: "05321112233");
    z.IlanBirak(ilan);

    var r1 = z.IlanSorgula("KI-0001", "05550000000");
    var r2 = z.IlanSorgula("KI-0099", "05321112233");
    Yaz(r1);
    Kontrol(!r1.Basarili && !r2.Basarili && r1.Mesaj == r2.Mesaj, "Yanlış telefon ve olmayan ilan aynı mesajla reddedildi");

    var r3 = z.IlanSorgula("ki1", "0532 111 22 33");
    Yaz(r3);
    Kontrol(r3.Basarili && r3.Mesaj.Contains("açık") && r3.Mesaj.Contains("Henüz"), "Açık ilan, benzer eşya yok");

    var e = Esya(k[0], "Cüzdan", 2, renk: "Kahverengi", aciklama: "Deri");
    s.EsyaKaydet(e);
    var r4 = z.IlanSorgula("KI-0001", "05321112233");
    Yaz(r4);
    Kontrol(r4.Basarili && r4.Mesaj.Contains("benzeyen") && !r4.Mesaj.Contains("KE-0001"), "Benzer eşya var denildi ama eşyanın ayrıntısı gösterilmedi");

    i.Eslestir(ilan.Id, e.Id);
    var r5 = z.IlanSorgula("KI-0001", "05321112233");
    Yaz(r5);
    Kontrol(r5.Basarili && r5.Mesaj.Contains("bulundu") && r5.Mesaj.Contains("KE-0001"), "Eşleşen ilan: eşyanız bulundu, takip no verildi");

    s.TeslimEt(e.Id, Kisi());
    var r6 = z.IlanSorgula("KI-0001", "05321112233");
    Yaz(r6);
    Kontrol(r6.Basarili && r6.Mesaj.Contains("teslim edildi"), "Teslimden sonra: eşyanız teslim edildi");
});

Senaryo("S25 - Herkes şifresiz ekranda bekleyen eşyaları görür; gizli bilgiler gösterilmez", () =>
{
    var (s, _, depo, k) = Kur();
    var z = new ZiyaretciServisi(depo.Ilan, depo.Esya, () => bugun);
    var cuzdan = Esya(k[0], "Cüzdan", 2, renk: "Kahverengi", aciklama: "İçinde 200 TL var");
    var termos = Esya(k[0], "Termos", 5);
    s.EsyaKaydet(cuzdan); s.EsyaKaydet(termos);
    s.TeslimEt(termos.Id, Kisi());

    var liste = z.BekleyenEsyalar();
    Kontrol(liste.Count == 1 && liste[0].TakipNo == cuzdan.TakipNo, "Yalnızca sahibini bekleyen eşya listelendi (teslim edilen yok)");
    var alanlar = typeof(HerkeseAcikEsya).GetProperties().Select(p => p.Name).ToList();
    Kontrol(!alanlar.Any(a => a is "Aciklama" or "Renk" or "SeriNo" or "BelgeKimlikNo" or "BulanKisi"), "Listede tarif, renk, seri no, kimlik no ve bulan kişi yok");
    Kontrol(z.BekleyenEsyalar("cüzdan").Count == 1 && z.BekleyenEsyalar("ke-0001").Count == 1, "Ad ve takip no ile arama çalıştı");
    Kontrol(z.BekleyenEsyalar("200 TL").Count == 0, "Tarifteki bilgiyle arama yapılamadı");
});

Console.WriteLine();
Console.WriteLine($"Toplam: {basarili} kontrol başarılı, {hatali} kontrol hatalı.");
return hatali == 0 ? 0 : 1;
