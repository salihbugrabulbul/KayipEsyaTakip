using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Giriş yapmadan açılan ziyaretçi penceresi: kayıp ilanı bırakma ve ilan durumunu sorgulama.
/// Ziyaretçi bulunan eşyaların listesini göremez; eşleştirme ve teslim görevlinin işidir (K19).
/// </summary>
public partial class ZiyaretciForm : Form
{
    private static readonly Color HataArka = Color.FromArgb(254, 226, 226);
    private static readonly Color HataYazi = Color.FromArgb(153, 27, 27);

    private readonly ZiyaretciServisi _servis;
    private readonly bool _sorguyaOdaklan;

    /// <param name="sorguyaOdaklan">true ise pencere "Eşyam bulundu mu?" kutusu seçili açılır.</param>
    public ZiyaretciForm(ZiyaretciServisi servis, bool sorguyaOdaklan = false)
    {
        _servis = servis;
        _sorguyaOdaklan = sorguyaOdaklan;
        InitializeComponent();
        Tema.Uygula(this);
    }

    private void ZiyaretciForm_Load(object? sender, EventArgs e)
    {
        dtpTarih.Value = DateTime.Today;
        dtpTarih.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1); // ileri tarih seçilemesin
        Arayuz.Guvenli(() =>
        {
            foreach (var k in _servis.KategorileriGetir())
                cmbKategori.Items.Add(new SecimOgesi<EsyaKategorisi>(k.Ad, k));
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
        });
        if (_sorguyaOdaklan) ActiveControl = txtIlanNo;
    }

    private EsyaKategorisi? SeciliKategori => (cmbKategori.SelectedItem as SecimOgesi<EsyaKategorisi>)?.Deger;

    private void CmbKategori_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Kimlik kartı kaybedenin T.C. no'su zorunludur (K12): bulunan kartla karşılaştırılır.
        lblKimlikNo.Text = SeciliKategori is KimlikBelgesiKategori ? "T.C. kimlik no *" : "T.C. kimlik no";
    }

    private void BtnGonder_Click(object? sender, EventArgs e)
    {
        var kategori = SeciliKategori;
        if (kategori is null) return;

        var ilan = new KayipIlani(kategori)
        {
            EsyaAdi = txtEsyaAdi.Text,
            Aciklama = txtAciklama.Text.Trim(),
            Renk = txtRenk.Text.Trim(),
            KaybettigiYer = txtYer.Text.Trim(),
            KayipTarihi = dtpTarih.Value.Date,
            SahipAdSoyad = txtAdSoyad.Text,
            SahipTelefon = txtTelefon.Text,
            SahipKimlikNo = txtKimlikNo.Text
        };

        Arayuz.Guvenli(() =>
        {
            var sonuc = _servis.IlanBirak(ilan);
            Arayuz.SonucuGoster(this, sonuc);
            if (!sonuc.Basarili) return;

            // Sorgu alanlarını yeni ilanla doldur, bildirim alanlarını temizle.
            txtIlanNo.Text = ilan.IlanNo;
            txtSorguTelefon.Text = txtTelefon.Text;
            SonucuYaz(true, $"İlan numaranız: {ilan.IlanNo}\n\nBu numarayı not edin. Durumu buradan sorgulayabilirsiniz.");
            foreach (var t in new[] { txtEsyaAdi, txtAciklama, txtRenk, txtYer, txtAdSoyad, txtTelefon, txtKimlikNo })
                t.Clear();
            dtpTarih.Value = DateTime.Today;
        });
    }

    private void BtnSorgula_Click(object? sender, EventArgs e)
    {
        Arayuz.Guvenli(() =>
        {
            var sonuc = _servis.IlanSorgula(txtIlanNo.Text, txtSorguTelefon.Text);
            SonucuYaz(sonuc.Basarili, sonuc.Mesaj);
        });
    }

    private void SonucuYaz(bool basarili, string mesaj)
    {
        lblSonuc.Text = mesaj;
        lblSonuc.BackColor = basarili ? Tema.Secili : HataArka;
        lblSonuc.ForeColor = basarili ? Color.FromArgb(30, 64, 175) : HataYazi;
        lblSonuc.Visible = true;
    }
}
