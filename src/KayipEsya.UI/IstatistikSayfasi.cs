using KayipEsya.BLL;

namespace KayipEsya.UI;

/// <summary>Bürodaki eşya ve ilanların özeti. Hesaplama IstatistikServisi'ndedir; sayfa yalnızca gösterir.</summary>
public partial class IstatistikSayfasi : UserControl, ISayfa
{
    private readonly IstatistikServisi _servis;
    private readonly Label _kartToplam;
    private readonly Label _kartBekleyen;
    private readonly Label _kartUlasma;
    private readonly Label _kartIlan;

    public IstatistikSayfasi(IstatistikServisi servis)
    {
        _servis = servis;
        InitializeComponent();
        Tema.Uygula(this);

        _kartToplam = Tema.OzetKartiEkle(tlpKartlar, 0, "Kayıtlı eşya");
        _kartBekleyen = Tema.OzetKartiEkle(tlpKartlar, 1, "Bekleyen / süresi dolan");
        _kartUlasma = Tema.OzetKartiEkle(tlpKartlar, 2, "Sahibine ulaşma oranı");
        _kartIlan = Tema.OzetKartiEkle(tlpKartlar, 3, "Açık / eşleşen ilan");
        _kartUlasma.ForeColor = Tema.Basari;

        Izgara.Kolon(dgvKategoriler, nameof(KategoriSatiri.Kategori), "Kategori", 170);
        Izgara.Kolon(dgvKategoriler, nameof(KategoriSatiri.Toplam), "Toplam", 90);
        Izgara.Kolon(dgvKategoriler, nameof(KategoriSatiri.Bekleyen), "Bekleyen", 90);
        Izgara.Kolon(dgvKategoriler, nameof(KategoriSatiri.SuresiDolan), "Süresi dolan", 110);
        Izgara.Kolon(dgvKategoriler, nameof(KategoriSatiri.TeslimEdilen), "Teslim edilen", 115);
        Izgara.Kolon(dgvKategoriler, nameof(KategoriSatiri.EldenCikarilan), "Elden çıkarılan", 125);
        Izgara.Kolon(dgvKategoriler, nameof(KategoriSatiri.SahibineUlasmaYuzdesi), "Sahibine ulaşma %", 140, "0.#");
        Izgara.SonKolonuDoldur(dgvKategoriler);

        Izgara.Kolon(dgvYerler, nameof(YerSatiri.Yer), "Yer", 500);
        Izgara.Kolon(dgvYerler, nameof(YerSatiri.EsyaSayisi), "Eşya sayısı", 120);
        Izgara.SonKolonuDoldur(dgvYerler);
    }

    public void Yenile()
    {
        var ist = _servis.Hesapla();
        var g = ist.Genel;

        _kartToplam.Text = g.Toplam.ToString();
        _kartBekleyen.Text = $"{g.Bekleyen} / {g.SuresiDolan}";
        _kartUlasma.Text = g.SahibineUlasmaYuzdesi is double y ? $"%{y:0.#}" : "-";
        _kartIlan.Text = $"{ist.AcikIlan} / {ist.EslesenIlan}";

        lblOzet.Text =
            $"Teslim edilen: {g.TeslimEdilen}     Elden çıkarılan: {g.EldenCikarilan}     Kapanan ilan: {ist.KapananIlan}     " +
            $"Son 30 günde bulunan: {ist.Son30GundeKaydedilen}     " +
            $"Ortalama teslim süresi: {(ist.OrtalamaTeslimGunu is double gun ? $"{gun:0.#} gün" : "-")}\n" +
            "Sahibine ulaşma oranı = teslim edilen / (teslim edilen + elden çıkarılan)";

        dgvKategoriler.DataSource = ist.Kategoriler.Append(g).ToList(); // son satır: toplam
        dgvYerler.DataSource = ist.EnCokEsyaBulunanYerler.ToList();
    }

    private void BtnYenile_Click(object? sender, EventArgs e) => Arayuz.Guvenli(Yenile);
}
