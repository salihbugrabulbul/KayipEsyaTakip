using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>Görevli hesapları. Menüde yalnızca yöneticiye görünür; kurallar GorevliServisi'ndedir.</summary>
public partial class GorevlilerSayfasi : UserControl, ISayfa
{
    private readonly GorevliServisi _servis;
    private IReadOnlyList<GorevliHesabi> _hesaplar = Array.Empty<GorevliHesabi>();

    public GorevlilerSayfasi(GorevliServisi servis)
    {
        _servis = servis;
        InitializeComponent();
        Tema.Uygula(this);

        Izgara.Kolon(dgvGorevliler, nameof(GorevliSatiri.AdSoyad), "Ad soyad", 240);
        Izgara.Kolon(dgvGorevliler, nameof(GorevliSatiri.KullaniciAdi), "Kullanıcı adı", 200);
        Izgara.Kolon(dgvGorevliler, nameof(GorevliSatiri.Rol), "Rol", 150);
        Izgara.Kolon(dgvGorevliler, nameof(GorevliSatiri.Durum), "Durum", 120);
        Izgara.SonKolonuDoldur(dgvGorevliler);
    }

    public void Yenile() => ListeyiYenile(SeciliHesap()?.Gorevli.Id);

    private void ListeyiYenile(int? secilecekId)
    {
        _hesaplar = _servis.Listele();
        dgvGorevliler.DataSource = _hesaplar.Select(h => new GorevliSatiri
        {
            Id = h.Gorevli.Id, AdSoyad = h.Gorevli.AdSoyad, KullaniciAdi = h.Gorevli.KullaniciAdi,
            Rol = h.Gorevli.RolMetni, Durum = h.Aktif ? "Aktif" : "Pasif"
        }).ToList();
        Izgara.SatiriSec<GorevliSatiri>(dgvGorevliler, secilecekId, s => s.Id);
        DugmeleriGuncelle();
    }

    private GorevliHesabi? SeciliHesap()
    {
        if (dgvGorevliler.CurrentRow?.DataBoundItem is not GorevliSatiri satir) return null;
        return _hesaplar.FirstOrDefault(h => h.Gorevli.Id == satir.Id);
    }

    private void DugmeleriGuncelle()
    {
        var h = SeciliHesap();
        btnYeniGorevli.Enabled = _servis.YonetebilirMi;
        btnAktiflik.Enabled = _servis.YonetebilirMi && h is not null;
        btnAktiflik.Text = h is { Aktif: false } ? "Aktif et" : "Pasife al";
    }

    private void DgvGorevliler_SelectionChanged(object? sender, EventArgs e) => DugmeleriGuncelle();

    private void BtnYeniGorevli_Click(object? sender, EventArgs e)
    {
        using var form = new GorevliForm(_servis);
        if (form.ShowDialog(Arayuz.Sahip(this)) == DialogResult.OK)
            Arayuz.Guvenli(() => ListeyiYenile(null));
    }

    private void BtnAktiflik_Click(object? sender, EventArgs e)
    {
        var h = SeciliHesap();
        if (h is null) return;
        bool yeniDurum = !h.Aktif;
        if (!yeniDurum)
        {
            var onay = MessageBox.Show(Arayuz.Sahip(this),
                $"{h.Gorevli.AdSoyad} pasife alınacak ve artık giriş yapamayacak. Devam edilsin mi?",
                "Hesabı pasife al", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (onay != DialogResult.Yes) return;
        }

        Arayuz.Guvenli(() =>
        {
            Arayuz.SonucuGoster(Arayuz.Sahip(this), _servis.AktiflikDegistir(h.Gorevli.Id, yeniDurum));
            ListeyiYenile(h.Gorevli.Id);
        });
    }
}
