using System.Text;
using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Eşyalar sayfası: özet kartları, arama/filtre, renkli durum etiketli liste ve seçili eşyanın ayrıntı paneli.
/// Sayfa iş kuralı içermez; girdiyi servislere iletir, sonucu gösterir.
/// </summary>
public partial class EsyalarSayfasi : UserControl, ISayfa
{
    private readonly EsyaServisi _servis;
    private readonly IlanServisi _ilanServisi;
    private readonly IstatistikServisi _istatistikServisi;
    private readonly Gorevli _oturum;

    private readonly Label _kartBekleyen;
    private readonly Label _kartSuresiDolan;
    private readonly Label _kartAcikIlan;
    private readonly Label _kartUlasma;

    private IReadOnlyList<BulunanEsya> _gosterilenler = Array.Empty<BulunanEsya>();
    private int? _ilanBilgisiIlanId;
    private bool _yukleniyor = true;

    /// <summary>Ayrıntı panelindeki ilan bilgisine tıklanınca ana form ilanlar sayfasını açar.</summary>
    public event Action<int?>? IlanAcIstegi;

    public EsyalarSayfasi(EsyaServisi servis, IlanServisi ilanServisi, IstatistikServisi istatistikServisi, Gorevli oturum)
    {
        _servis = servis;
        _ilanServisi = ilanServisi;
        _istatistikServisi = istatistikServisi;
        _oturum = oturum;
        InitializeComponent();
        Tema.Uygula(this);

        _kartBekleyen = Tema.OzetKartiEkle(tlpKartlar, 0, "Bekleyen eşya");
        _kartSuresiDolan = Tema.OzetKartiEkle(tlpKartlar, 1, "Saklama süresi dolan");
        _kartAcikIlan = Tema.OzetKartiEkle(tlpKartlar, 2, "Açık kayıp ilanı");
        _kartUlasma = Tema.OzetKartiEkle(tlpKartlar, 3, "Sahibine ulaşan");
        _kartSuresiDolan.ForeColor = Tema.Tehlike;
        _kartUlasma.ForeColor = Tema.Basari;

        // Elden çıkarma yalnızca yöneticinin işi (K7); görevli bu düğmeyi hiç görmez. Servis yine de kontrol eder.
        btnEldenCikar.Visible = _oturum.EldenCikarabilirMi;

        KolonlariOlustur();
        FiltreleriDoldur();
        _yukleniyor = false;
    }

    private void KolonlariOlustur()
    {
        Izgara.Kolon(dgvEsyalar, nameof(EsyaSatiri.TakipNo), "Takip no", 85);
        Izgara.Kolon(dgvEsyalar, nameof(EsyaSatiri.Ad), "Eşya", 170);
        Izgara.Kolon(dgvEsyalar, nameof(EsyaSatiri.Kategori), "Kategori", 105);
        Izgara.Kolon(dgvEsyalar, nameof(EsyaSatiri.BulunmaTarihi), "Bulunma", 90, "dd.MM.yyyy");
        Izgara.Kolon(dgvEsyalar, nameof(EsyaSatiri.Durum), "Durum", 130);
        Izgara.SonKolonuDoldur(dgvEsyalar);
    }

    private void FiltreleriDoldur()
    {
        Arayuz.Guvenli(() =>
        {
            cmbKategori.Items.Add(new SecimOgesi<EsyaKategorisi>("Tüm kategoriler", null));
            foreach (var k in _servis.KategorileriGetir())
                cmbKategori.Items.Add(new SecimOgesi<EsyaKategorisi>(k.Ad, k));
            cmbKategori.SelectedIndex = 0;
        });
        cmbDurum.Items.Add(new SecimOgesi<EsyaDurumu?>("Tüm durumlar", null));
        cmbDurum.Items.Add(new SecimOgesi<EsyaDurumu?>("Bekliyor", EsyaDurumu.Bekliyor));
        cmbDurum.Items.Add(new SecimOgesi<EsyaDurumu?>("Teslim edildi", EsyaDurumu.TeslimEdildi));
        cmbDurum.Items.Add(new SecimOgesi<EsyaDurumu?>("Elden çıkarıldı", EsyaDurumu.EldenCikarildi));
        cmbDurum.SelectedIndex = 0;
    }

    public void Yenile() => ListeyiYenile(SeciliEsya()?.Id);

    private void ListeyiYenile(int? secilecekId = null)
    {
        var kategori = (cmbKategori.SelectedItem as SecimOgesi<EsyaKategorisi>)?.Deger;
        var durum = (cmbDurum.SelectedItem as SecimOgesi<EsyaDurumu?>)?.Deger;
        var bugun = DateTime.Now;

        IReadOnlyList<BulunanEsya> sonuc = _servis.Ara(txtAra.Text, kategori?.Id, durum);
        if (chkSuresiDolanlar.Checked)
            sonuc = sonuc.Where(x => x.Durum == EsyaDurumu.Bekliyor && x.SaklamaSuresiDolduMu(bugun)).ToList();

        _gosterilenler = sonuc;
        dgvEsyalar.DataSource = sonuc.Select(x => new EsyaSatiri
        {
            Id = x.Id, TakipNo = x.TakipNo, Ad = x.Ad, Kategori = x.Kategori.Ad, Renk = x.Renk,
            BulunduguYer = x.BulunduguYer, BulunmaTarihi = x.BulunmaTarihi, SaklamaBitis = x.SaklamaBitisTarihi,
            Durum = x.Durum == EsyaDurumu.Bekliyor && x.SaklamaSuresiDolduMu(bugun) ? "Süresi doldu" : x.DurumMetni
        }).ToList();

        Izgara.SatiriSec<EsyaSatiri>(dgvEsyalar, secilecekId, s => s.Id);
        lblSayi.Left = lblBaslik.Right + 10;
        lblSayi.Text = $"{sonuc.Count} kayıt";
        KartlariGuncelle();
        DetayiGoster();
    }

    private void KartlariGuncelle()
    {
        var ist = _istatistikServisi.Hesapla();
        _kartBekleyen.Text = ist.Genel.Bekleyen.ToString();
        _kartSuresiDolan.Text = ist.Genel.SuresiDolan.ToString();
        _kartAcikIlan.Text = ist.AcikIlan.ToString();
        _kartUlasma.Text = ist.Genel.SahibineUlasmaYuzdesi is double y ? $"%{y:0}" : "-";
    }

    private BulunanEsya? SeciliEsya()
    {
        if (dgvEsyalar.CurrentRow?.DataBoundItem is not EsyaSatiri satir) return null;
        return _gosterilenler.FirstOrDefault(x => x.Id == satir.Id);
    }

    private void DetayiGoster()
    {
        var e = SeciliEsya();
        bool bekliyor = e?.Durum == EsyaDurumu.Bekliyor;
        btnTeslimEt.Enabled = bekliyor;
        btnDuzenle.Enabled = bekliyor;
        btnEldenCikar.Enabled = bekliyor;
        lblIlanBilgi.Visible = false;
        _ilanBilgisiIlanId = null;

        if (e is null)
        {
            lblDetayBaslik.Text = "Bir eşya seçin";
            lblDetay.Text = "Ayrıntıları görmek için listeden bir eşya seçin.";
            return;
        }

        lblDetayBaslik.Text = $"{e.TakipNo}  ·  {e.Ad}";
        var bugun = DateTime.Now;
        var sb = new StringBuilder();
        sb.AppendLine($"Kategori:  {e.Kategori.Ad}");
        if (e.Renk.Length > 0) sb.AppendLine($"Renk:  {e.Renk}");
        sb.AppendLine($"Bulunduğu yer:  {e.BulunduguYer}");
        if (e.BulanKisi.Length > 0) sb.AppendLine($"Bulan:  {e.BulanKisi}");
        sb.AppendLine($"Bulunma:  {e.BulunmaTarihi:dd.MM.yyyy}");
        if (e.Durum == EsyaDurumu.Bekliyor)
        {
            var kalan = (e.SaklamaBitisTarihi - bugun.Date).Days;
            sb.AppendLine(kalan >= 0
                ? $"Saklama sonu:  {e.SaklamaBitisTarihi:dd.MM.yyyy} ({kalan} gün kaldı)"
                : $"Saklama sonu:  {e.SaklamaBitisTarihi:dd.MM.yyyy} (süresi doldu)");
        }
        sb.AppendLine($"Kaydeden:  {e.KaydedenGorevliAdi ?? "-"}");
        if (e.Aciklama.Length > 0) sb.AppendLine($"Açıklama:  {e.Aciklama}");
        if (e.Teslim is { } t)
        {
            sb.AppendLine();
            sb.AppendLine($"Teslim alan:  {t.AdSoyad} ({t.Telefon})");
            sb.AppendLine($"Teslim:  {t.TeslimTarihi:dd.MM.yyyy HH:mm}, {t.TeslimEdenGorevliAdi ?? "-"}");
        }
        if (e.EldenCikarma is { } c)
        {
            sb.AppendLine();
            sb.AppendLine($"Elden çıkarma:  {c.Tur.Metin()}, {c.Tarih:dd.MM.yyyy}, {c.GorevliAdi ?? "-"}");
            sb.AppendLine(c.Aciklama);
        }
        lblDetay.Text = sb.ToString();

        Arayuz.Guvenli(() => IlanBilgisiniGoster(e));
    }

    /// <summary>Eşya bir ilana bağlıysa onu, değilse benzeyen ilk açık ilanı gösterir.</summary>
    private void IlanBilgisiniGoster(BulunanEsya e)
    {
        var bagli = _servis.BagliIlan(e.Id);
        if (bagli is not null)
        {
            lblIlanBilgi.Text = $"Bağlı ilan: {bagli.IlanNo}\nSahibi {bagli.SahipAdSoyad}, {bagli.SahipTelefon}";
            _ilanBilgisiIlanId = bagli.Id;
            lblIlanBilgi.Visible = true;
            return;
        }
        if (e.Durum != EsyaDurumu.Bekliyor) return;

        var oneri = _ilanServisi.EsyaIcinAcikIlanlar(e.Id).FirstOrDefault();
        if (oneri is null) return;
        lblIlanBilgi.Text = $"{oneri.Ilan.IlanNo} ilanına benziyor ({oneri.Puan} puan)\nİncelemek için tıklayın.";
        _ilanBilgisiIlanId = oneri.Ilan.Id;
        lblIlanBilgi.Visible = true;
    }

    private void FiltreDegisti(object? sender, EventArgs e)
    {
        if (_yukleniyor) return;
        Arayuz.Guvenli(() => ListeyiYenile(SeciliEsya()?.Id));
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        _yukleniyor = true;
        txtAra.Clear();
        cmbKategori.SelectedIndex = 0;
        cmbDurum.SelectedIndex = 0;
        chkSuresiDolanlar.Checked = false;
        _yukleniyor = false;
        Arayuz.Guvenli(() => ListeyiYenile());
    }

    private void DgvEsyalar_SelectionChanged(object? sender, EventArgs e) => DetayiGoster();

    private void DgvEsyalar_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && SeciliEsya()?.Durum == EsyaDurumu.Bekliyor)
            BtnTeslimEt_Click(sender, e);
    }

    private void LblIlanBilgi_Click(object? sender, EventArgs e)
    {
        if (_ilanBilgisiIlanId is int id) IlanAcIstegi?.Invoke(id);
    }

    private void BtnYeniEsya_Click(object? sender, EventArgs e)
    {
        using var form = new EsyaKayitForm(_servis);
        if (form.ShowDialog(Arayuz.Sahip(this)) != DialogResult.OK || form.KaydedilenId is not int yeniId)
            return;

        Arayuz.Guvenli(() =>
        {
            ListeyiYenile(yeniId);

            // Yeni eşya, bekleyen bir kayıp ilanına benziyorsa görevliye hemen haber ver.
            var oneriler = _ilanServisi.EsyaIcinAcikIlanlar(yeniId);
            if (oneriler.Count == 0) return;

            var liste = string.Join("\n", oneriler.Take(5).Select(a =>
                $"• {a.Ilan.IlanNo} - {a.Ilan.EsyaAdi} ({a.Ilan.SahipAdSoyad}), puan {a.Puan}"));
            var cevap = MessageBox.Show(Arayuz.Sahip(this),
                $"Bu eşya şu açık kayıp ilanlarına benziyor:\n\n{liste}\n\nİlanlar sayfasında incelemek ister misiniz?",
                "Olası eşleşme", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (cevap == DialogResult.Yes)
                IlanAcIstegi?.Invoke(oneriler[0].Ilan.Id);
        });
    }

    private void BtnTeslimEt_Click(object? sender, EventArgs e)
    {
        var esya = SeciliEsya();
        if (esya is null) return;

        // Eşya bir ilanla eşleşmişse teslim formunu ilan sahibinin bilgileriyle doldur.
        TeslimBilgisi? onBilgi = null;
        Arayuz.Guvenli(() =>
        {
            var ilan = _servis.BagliIlan(esya.Id);
            if (ilan is not null)
                onBilgi = new TeslimBilgisi { AdSoyad = ilan.SahipAdSoyad, Telefon = ilan.SahipTelefon, KimlikNo = ilan.SahipKimlikNo ?? "" };
        });

        using var form = new TeslimForm(_servis, esya, onBilgi);
        form.ShowDialog(Arayuz.Sahip(this));
        // Teslim reddedilse bile kaydın güncel durumunu görmek için listeyi yenile.
        Arayuz.Guvenli(() => ListeyiYenile(esya.Id));
    }

    private void BtnDuzenle_Click(object? sender, EventArgs e)
    {
        var esya = SeciliEsya();
        if (esya is null) return;
        using var form = new EsyaKayitForm(_servis, esya);
        if (form.ShowDialog(Arayuz.Sahip(this)) == DialogResult.OK)
            Arayuz.Guvenli(() => ListeyiYenile(esya.Id));
    }

    private void BtnEldenCikar_Click(object? sender, EventArgs e)
    {
        var esya = SeciliEsya();
        if (esya is null) return;
        using var form = new EldenCikarmaForm(_servis, esya);
        form.ShowDialog(Arayuz.Sahip(this));
        Arayuz.Guvenli(() => ListeyiYenile(esya.Id));
    }
}
