using KayipEsya.BLL;
using KayipEsya.DAL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>Sayfaların ortak işlemi: sayfa her gösterildiğinde verisini yeniler.</summary>
internal interface ISayfa
{
    void Yenile();
}

/// <summary>
/// Uygulamanın tek ana penceresi. Solda menü, sağda seçilen sayfa (Eşyalar, Kayıp ilanları, İstatistikler, Görevliler).
/// Sayfalar UserControl'dür; ilk açıldıklarında oluşturulur, sonra yeniden kullanılır.
/// </summary>
public partial class AnaForm : Form
{
    private readonly Gorevli _oturum;
    private readonly EsyaServisi _esyaServisi;
    private readonly IlanServisi _ilanServisi;
    private readonly IstatistikServisi _istatistikServisi;
    private readonly GorevliServisi _gorevliServisi;

    private EsyalarSayfasi? _esyalar;
    private IlanlarSayfasi? _ilanlar;
    private IstatistikSayfasi? _istatistik;
    private GorevlilerSayfasi? _gorevliler;

    public AnaForm(DepoSeti depolar, Gorevli oturum)
    {
        _oturum = oturum;
        _esyaServisi = new EsyaServisi(depolar.Esya, depolar.Ilan, oturum);
        _ilanServisi = new IlanServisi(depolar.Ilan, depolar.Esya, oturum);
        _istatistikServisi = new IstatistikServisi(depolar.Esya, depolar.Ilan);
        _gorevliServisi = new GorevliServisi(depolar.Gorevli, oturum);

        InitializeComponent();
        Tema.Uygula(this);

        Text = $"Kayıp Eşya Takip - {oturum.AdSoyad}";
        lblOturum.Text = $"{oturum.AdSoyad}\n{oturum.RolMetni}\n{depolar.KaynakAciklamasi}";
        btnGorevliler.Visible = _gorevliServisi.YonetebilirMi;
    }

    /// <summary>Kullanıcı "Oturumu kapat" dediyse true; program giriş ekranına döner.</summary>
    public bool OturumKapatildi { get; private set; }

    private void AnaForm_Load(object? sender, EventArgs e) => EsyalariGoster();

    private void SayfaGoster(UserControl sayfa, Button menuDugmesi)
    {
        if (!pnlIcerik.Controls.Contains(sayfa))
        {
            pnlIcerik.Controls.Clear();
            sayfa.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(sayfa);
        }
        Tema.MenuSec(menuDugmesi, btnEsyalar, btnIlanlar, btnIstatistik, btnGorevliler);
        if (sayfa is ISayfa s) Arayuz.Guvenli(s.Yenile);
    }

    private void EsyalariGoster()
    {
        if (_esyalar is null)
        {
            _esyalar = new EsyalarSayfasi(_esyaServisi, _ilanServisi, _istatistikServisi, _oturum);
            _esyalar.IlanAcIstegi += IlanlariGoster;
        }
        SayfaGoster(_esyalar, btnEsyalar);
    }

    private void IlanlariGoster(int? seciliIlanId)
    {
        _ilanlar ??= new IlanlarSayfasi(_ilanServisi, _esyaServisi);
        Arayuz.Guvenli(() => _ilanlar.SecilecekIlan(seciliIlanId));
        SayfaGoster(_ilanlar, btnIlanlar);
    }

    private void BtnEsyalar_Click(object? sender, EventArgs e) => EsyalariGoster();

    private void BtnIlanlar_Click(object? sender, EventArgs e) => IlanlariGoster(null);

    private void BtnIstatistik_Click(object? sender, EventArgs e)
    {
        _istatistik ??= new IstatistikSayfasi(_istatistikServisi);
        SayfaGoster(_istatistik, btnIstatistik);
    }

    private void BtnGorevliler_Click(object? sender, EventArgs e)
    {
        _gorevliler ??= new GorevlilerSayfasi(_gorevliServisi);
        SayfaGoster(_gorevliler, btnGorevliler);
    }

    private void BtnParola_Click(object? sender, EventArgs e)
    {
        using var form = new ParolaForm(_gorevliServisi);
        form.ShowDialog(this);
    }

    private void BtnCikis_Click(object? sender, EventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }
}
