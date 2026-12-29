using System.Text;
using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Kayıp ilanları sayfası. Seçili açık ilan için büroda bekleyen eşyalar puan ve gerekçeyle gösterilir;
/// görevli uygun eşyayı ilanla eşleştirir. Eşleşen eşya, teslim formunda ilan sahibinin bilgileriyle açılır.
/// </summary>
public partial class IlanlarSayfasi : UserControl, ISayfa
{
    private readonly IlanServisi _ilanServisi;
    private readonly EsyaServisi _esyaServisi;
    private int? _secilecekIlanId;
    private IReadOnlyList<KayipIlani> _ilanlar = Array.Empty<KayipIlani>();
    private IReadOnlyList<EslesmeAdayi> _adaylar = Array.Empty<EslesmeAdayi>();
    private bool _yukleniyor = true;

    public IlanlarSayfasi(IlanServisi ilanServisi, EsyaServisi esyaServisi)
    {
        _ilanServisi = ilanServisi;
        _esyaServisi = esyaServisi;
        InitializeComponent();
        Tema.Uygula(this);
        KolonlariOlustur();

        cmbDurum.Items.Add(new SecimOgesi<IlanDurumu?>("Açık ilanlar", IlanDurumu.Acik));
        cmbDurum.Items.Add(new SecimOgesi<IlanDurumu?>("Eşleşenler", IlanDurumu.Eslesti));
        cmbDurum.Items.Add(new SecimOgesi<IlanDurumu?>("Kapananlar", IlanDurumu.Kapandi));
        cmbDurum.Items.Add(new SecimOgesi<IlanDurumu?>("Tüm ilanlar", null));
        cmbDurum.SelectedIndex = 0;
        _yukleniyor = false;
    }

    /// <summary>Sayfa bir sonraki yenilemede bu ilanı seçsin (ör. eşyalar sayfasındaki öneriye tıklanınca).</summary>
    public void SecilecekIlan(int? ilanId)
    {
        if (!ilanId.HasValue) return;
        _secilecekIlanId = ilanId;
        // Seçilecek ilan açık değilse görünmesi için "Tüm ilanlar" filtresine geç.
        var ilan = _ilanServisi.Getir(ilanId.Value);
        _yukleniyor = true;
        cmbDurum.SelectedIndex = ilan?.Durum == IlanDurumu.Acik ? 0 : 3;
        _yukleniyor = false;
    }

    private void KolonlariOlustur()
    {
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.IlanNo), "İlan no", 80);
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.EsyaAdi), "Kaybolan eşya", 170);
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.Kategori), "Kategori", 105);
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.KaybettigiYer), "Kaybettiği yer", 150);
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.KayipTarihi), "Kayıp tarihi", 95, "dd.MM.yyyy");
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.Sahip), "Sahibi", 130);
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.Bildiren), "Bildiren", 85);
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.Durum), "Durum", 100);
        Izgara.Kolon(dgvIlanlar, nameof(IlanSatiri.EslesenEsya), "Eşleşen", 80);
        Izgara.SonKolonuDoldur(dgvIlanlar);

        Izgara.Kolon(dgvAdaylar, nameof(AdaySatiri.Puan), "Puan", 60);
        Izgara.Kolon(dgvAdaylar, nameof(AdaySatiri.TakipNo), "Takip no", 85);
        Izgara.Kolon(dgvAdaylar, nameof(AdaySatiri.Ad), "Eşya", 140);
        Izgara.Kolon(dgvAdaylar, nameof(AdaySatiri.BulunmaTarihi), "Bulunma", 90, "dd.MM.yyyy");
        Izgara.Kolon(dgvAdaylar, nameof(AdaySatiri.Gerekceler), "Neden benziyor?", 250);
        Izgara.SonKolonuDoldur(dgvAdaylar);
    }

    public void Yenile() => IlanlariYenile(_secilecekIlanId ?? SeciliIlan()?.Id);

    private void IlanlariYenile(int? secilecekId)
    {
        var durum = (cmbDurum.SelectedItem as SecimOgesi<IlanDurumu?>)?.Deger;
        _ilanlar = _ilanServisi.Listele(durum);
        dgvIlanlar.DataSource = _ilanlar.Select(i => new IlanSatiri
        {
            Id = i.Id, IlanNo = i.IlanNo, EsyaAdi = i.EsyaAdi, Kategori = i.Kategori.Ad, Renk = i.Renk,
            KaybettigiYer = i.KaybettigiYer, KayipTarihi = i.KayipTarihi, Sahip = i.SahipAdSoyad,
            Telefon = i.SahipTelefon, Durum = i.DurumMetni, Bildiren = i.KaydedenGorevliId is null ? "Ziyaretçi" : "Görevli",
            EslesenEsya = i.EslesenEsyaId.HasValue ? $"KE-{i.EslesenEsyaId:0000}" : ""
        }).ToList();

        Izgara.SatiriSec<IlanSatiri>(dgvIlanlar, secilecekId, s => s.Id);
        _secilecekIlanId = null;
        SeciliIlaniGoster();
    }

    private KayipIlani? SeciliIlan()
    {
        if (dgvIlanlar.CurrentRow?.DataBoundItem is not IlanSatiri satir) return null;
        return _ilanlar.FirstOrDefault(i => i.Id == satir.Id);
    }

    private EslesmeAdayi? SeciliAday()
    {
        if (dgvAdaylar.CurrentRow?.DataBoundItem is not AdaySatiri satir) return null;
        return _adaylar.FirstOrDefault(a => a.Esya.Id == satir.EsyaId);
    }

    private void SeciliIlaniGoster()
    {
        var ilan = SeciliIlan();
        _adaylar = ilan is { Durum: IlanDurumu.Acik } ? _ilanServisi.AdaylariGetir(ilan.Id) : Array.Empty<EslesmeAdayi>();
        dgvAdaylar.DataSource = _adaylar.Select(a => new AdaySatiri
        {
            EsyaId = a.Esya.Id, Puan = a.Puan, TakipNo = a.Esya.TakipNo, Ad = a.Esya.Ad, Renk = a.Esya.Renk,
            BulunduguYer = a.Esya.BulunduguYer, BulunmaTarihi = a.Esya.BulunmaTarihi, Gerekceler = a.Gerekceler
        }).ToList();

        bool acik = ilan?.Durum == IlanDurumu.Acik;
        btnDuzenle.Enabled = acik;
        btnKapat.Enabled = acik;
        btnEslestir.Enabled = acik && _adaylar.Count > 0;
        btnTeslimEt.Enabled = ilan?.Durum == IlanDurumu.Eslesti;

        if (ilan is null)
        {
            lblAdaylar.Text = "Bu ilana benzeyen, büroda bekleyen eşyalar";
            lblDetayBaslik.Text = "Bir ilan seçin";
            lblDetay.Text = "";
            return;
        }

        lblAdaylar.Text = acik
            ? $"{ilan.IlanNo} ilanına benzeyen eşyalar ({_adaylar.Count})"
            : $"{ilan.IlanNo} {ilan.DurumMetni.ToLower()}; aday aranmıyor";

        lblDetayBaslik.Text = $"{ilan.IlanNo}  ·  {ilan.EsyaAdi}";
        var sb = new StringBuilder();
        sb.AppendLine($"Kategori:  {ilan.Kategori.Ad}");
        if (ilan.Renk.Length > 0) sb.AppendLine($"Renk:  {ilan.Renk}");
        if (ilan.KaybettigiYer.Length > 0) sb.AppendLine($"Kaybettiği yer:  {ilan.KaybettigiYer}");
        sb.AppendLine($"Kayıp tarihi:  {ilan.KayipTarihi:dd.MM.yyyy}");
        sb.AppendLine($"Sahibi:  {ilan.SahipAdSoyad}");
        sb.AppendLine($"Telefon:  {ilan.SahipTelefon}");
        sb.AppendLine($"Bildiren:  {(ilan.KaydedenGorevliId is null ? "ziyaretçi (kendisi)" : "büro görevlisi")}, {ilan.OlusturmaZamani:dd.MM.yyyy HH:mm}");
        if (ilan.Aciklama.Length > 0) sb.AppendLine($"Açıklama:  {ilan.Aciklama}");
        if (ilan.EslesenEsyaId.HasValue)
            sb.AppendLine($"\nEşleşen eşya:  KE-{ilan.EslesenEsyaId:0000} ({ilan.EslesmeZamani:dd.MM.yyyy HH:mm})");
        else if (acik && _adaylar.Count == 0)
            sb.AppendLine("\nŞu an benzer bir eşya yok. Yeni eşya kaydedildiğinde program haber verir.");
        else if (acik)
            sb.AppendLine("\nSoldaki listeden doğru eşyayı seçip eşleştirin.");
        lblDetay.Text = sb.ToString();
    }

    private void DgvIlanlar_SelectionChanged(object? sender, EventArgs e) => Arayuz.Guvenli(SeciliIlaniGoster);

    private void CmbDurum_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor) return;
        Arayuz.Guvenli(() => IlanlariYenile(SeciliIlan()?.Id));
    }

    private void BtnYeniIlan_Click(object? sender, EventArgs e)
    {
        using var form = new IlanKayitForm(_ilanServisi);
        if (form.ShowDialog(Arayuz.Sahip(this)) != DialogResult.OK) return;

        _yukleniyor = true;
        cmbDurum.SelectedIndex = 0; // yeni ilan açık olarak kaydedilir
        _yukleniyor = false;
        Arayuz.Guvenli(() => IlanlariYenile(form.KaydedilenId));
    }

    private void BtnDuzenle_Click(object? sender, EventArgs e)
    {
        var ilan = SeciliIlan();
        if (ilan is null) return;
        using var form = new IlanKayitForm(_ilanServisi, ilan);
        if (form.ShowDialog(Arayuz.Sahip(this)) == DialogResult.OK)
            Arayuz.Guvenli(() => IlanlariYenile(ilan.Id));
    }

    private void BtnKapat_Click(object? sender, EventArgs e)
    {
        var ilan = SeciliIlan();
        if (ilan is null) return;
        var onay = MessageBox.Show(Arayuz.Sahip(this),
            $"{ilan.IlanNo} ({ilan.EsyaAdi}) kapatılacak. Sahibi vazgeçti veya eşyasını buldu mu?",
            "İlanı kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (onay != DialogResult.Yes) return;

        Arayuz.Guvenli(() =>
        {
            Arayuz.SonucuGoster(Arayuz.Sahip(this), _ilanServisi.Kapat(ilan.Id));
            IlanlariYenile(ilan.Id);
        });
    }

    private void BtnEslestir_Click(object? sender, EventArgs e)
    {
        var ilan = SeciliIlan();
        var aday = SeciliAday();
        if (ilan is null || aday is null)
        {
            MessageBox.Show(Arayuz.Sahip(this), "Önce bir ilan, sonra alttaki listeden bir eşya seçin.", "Seçim yok",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = MessageBox.Show(Arayuz.Sahip(this),
            $"{ilan.IlanNo} ({ilan.EsyaAdi}, {ilan.SahipAdSoyad}) ile {aday.Esya.TakipNo} ({aday.Esya.Ad}) eşleştirilsin mi?\n\nPuan: {aday.Puan}\n{aday.Gerekceler}",
            "Eşleştirme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes) return;

        Arayuz.Guvenli(() =>
        {
            var sonuc = _ilanServisi.Eslestir(ilan.Id, aday.Esya.Id);
            Arayuz.SonucuGoster(Arayuz.Sahip(this), sonuc);
            if (sonuc.Basarili)
            {
                _yukleniyor = true;
                cmbDurum.SelectedIndex = 1; // eşleşenler
                _yukleniyor = false;
            }
            IlanlariYenile(ilan.Id);
        });
    }

    private void BtnTeslimEt_Click(object? sender, EventArgs e)
    {
        var ilan = SeciliIlan();
        if (ilan?.EslesenEsyaId is not int esyaId) return;

        BulunanEsya? esya = null;
        Arayuz.Guvenli(() => esya = _esyaServisi.Getir(esyaId));
        if (esya is null) return;
        if (esya.Durum != EsyaDurumu.Bekliyor)
        {
            MessageBox.Show(Arayuz.Sahip(this), $"{esya.TakipNo} zaten {esya.DurumMetni.ToLower()}.", "Teslim",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onBilgi = new TeslimBilgisi
        {
            AdSoyad = ilan.SahipAdSoyad, Telefon = ilan.SahipTelefon, KimlikNo = ilan.SahipKimlikNo ?? ""
        };
        using var form = new TeslimForm(_esyaServisi, esya, onBilgi);
        form.ShowDialog(Arayuz.Sahip(this));
    }
}
