using KayipEsya.BLL;
using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Uygulamanın şifresiz açılan ana ekranı. Herkes büroda bekleyen eşyaları görür (gizli alanlar olmadan, K19),
/// kayıp ilanı bırakır ve ilanını sorgular. Eşya kaydı, teslim ve yönetim için "Görevli girişi" ile girilir.
/// </summary>
public partial class VitrinForm : Form
{
    private DepoSeti _depolar;
    private bool _ornekVeri;
    private ZiyaretciServisi _servis;
    private bool _yukleniyor = true;

    public VitrinForm(DepoSeti depolar, bool ornekVeri)
    {
        _depolar = depolar;
        _ornekVeri = ornekVeri;
        _servis = new ZiyaretciServisi(depolar.Ilan, depolar.Esya);
        InitializeComponent();
        Tema.Uygula(this);
        Tema.MenuSec(btnListe, btnBildir, btnSorgula);
        KaynakYaz();
    }

    private void KaynakYaz() =>
        lblKaynak.Text = _ornekVeri ? "Veri: örnek kayıtlar (bellekte)" : $"Veri: {_depolar.KaynakAciklamasi}";

    private void VitrinForm_Load(object? sender, EventArgs e)
    {
        Izgara.Kolon(dgvEsyalar, nameof(HerkeseAcikEsya.TakipNo), "Takip no", 90);
        Izgara.Kolon(dgvEsyalar, nameof(HerkeseAcikEsya.Ad), "Eşya", 220);
        Izgara.Kolon(dgvEsyalar, nameof(HerkeseAcikEsya.Kategori), "Kategori", 120);
        Izgara.Kolon(dgvEsyalar, nameof(HerkeseAcikEsya.BulunmaTarihi), "Bulunma tarihi", 110, "dd.MM.yyyy");
        Izgara.Kolon(dgvEsyalar, nameof(HerkeseAcikEsya.BulunduguYer), "Bulunduğu yer", 180);
        Izgara.SonKolonuDoldur(dgvEsyalar);

        KategorileriDoldur();
    }

    private void KategorileriDoldur()
    {
        _yukleniyor = true;
        cmbKategori.Items.Clear();
        Arayuz.Guvenli(() =>
        {
            cmbKategori.Items.Add(new SecimOgesi<EsyaKategorisi>("Tüm kategoriler", null));
            foreach (var k in _servis.KategorileriGetir())
                cmbKategori.Items.Add(new SecimOgesi<EsyaKategorisi>(k.Ad, k));
            cmbKategori.SelectedIndex = 0;
        });
        _yukleniyor = false;
        Yenile();
    }

    /// <summary>
    /// Bölüm MySQL sunucusuna bağlanır. Parola yalnızca bu pencerede girilir, dosyaya yazılmaz.
    /// Bağlantı kurulursa liste ve bütün işlemler o veritabanıyla devam eder.
    /// </summary>
    private void BtnBaglan_Click(object? sender, EventArgs e)
    {
        using var baglanti = new BaglantiFormu();
        if (baglanti.ShowDialog(this) != DialogResult.OK || baglanti.Depolar is null)
            return;

        _depolar = baglanti.Depolar;
        _ornekVeri = baglanti.OrnekVeriMi;
        _servis = new ZiyaretciServisi(_depolar.Ilan, _depolar.Esya);
        KaynakYaz();
        txtArama.Clear();
        KategorileriDoldur();
    }

    private void FiltreDegisti(object? sender, EventArgs e)
    {
        if (!_yukleniyor) Yenile();
    }

    private void Yenile()
    {
        Arayuz.Guvenli(() =>
        {
            var kategori = (cmbKategori.SelectedItem as SecimOgesi<EsyaKategorisi>)?.Deger;
            var liste = _servis.BekleyenEsyalar(txtArama.Text, kategori?.Id);
            dgvEsyalar.DataSource = liste.ToList();
            lblSayi.Text = $"{liste.Count} eşya sahibini bekliyor";
            lblBos.Visible = liste.Count == 0;
            if (lblBos.Visible) lblBos.BringToFront();
        });
    }

    private void BtnListe_Click(object? sender, EventArgs e) => Yenile();

    private void BtnBildir_Click(object? sender, EventArgs e) => ZiyaretciAc(sorgu: false);

    private void BtnSorgula_Click(object? sender, EventArgs e) => ZiyaretciAc(sorgu: true);

    private void ZiyaretciAc(bool sorgu)
    {
        using var form = new ZiyaretciForm(_servis, sorgu);
        form.ShowDialog(this);
    }

    /// <summary>
    /// Görevli/yönetici girişi. Giriş başarılıysa bu ekran gizlenir ve yönetim penceresi açılır.
    /// "Oturumu kapat" denirse bu ekrana dönülür; yönetim penceresi kapatılırsa uygulama kapanır.
    /// </summary>
    private void BtnGorevliGirisi_Click(object? sender, EventArgs e)
    {
        using var giris = new GirisFormu(new GirisServisi(_depolar.Gorevli), _ornekVeri);
        if (giris.ShowDialog(this) != DialogResult.OK || giris.Oturum is null)
            return;

        Hide();
        using (var anaForm = new AnaForm(_depolar, giris.Oturum))
        {
            anaForm.ShowDialog();
            if (!anaForm.OturumKapatildi)
            {
                Close();
                return;
            }
        }
        Show();
        Yenile();
    }
}
