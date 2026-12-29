using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Büroya getirilen eşyanın kaydedildiği ekran. Düzenlenecek eşya verilirse aynı form düzeltme için açılır.
/// </summary>
public partial class EsyaKayitForm : Form
{
    private readonly EsyaServisi _servis;
    private readonly BulunanEsya? _duzenlenecek;

    /// <param name="duzenlenecek">Doluysa form bu eşyanın bilgileriyle açılır ve "Güncelle" yapar.</param>
    public EsyaKayitForm(EsyaServisi servis, BulunanEsya? duzenlenecek = null)
    {
        _servis = servis;
        _duzenlenecek = duzenlenecek;
        InitializeComponent();
        Tema.Uygula(this);
    }

    /// <summary>Kayıt başarılıysa eşyanın Id'si; liste bu satırı seçer.</summary>
    public int? KaydedilenId { get; private set; }

    private void EsyaKayitForm_Load(object? sender, EventArgs e)
    {
        dtpTarih.Value = DateTime.Today;
        dtpTarih.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1); // ileri tarih seçilemesin

        Arayuz.Guvenli(() =>
        {
            foreach (var k in _servis.KategorileriGetir())
                cmbKategori.Items.Add(new SecimOgesi<EsyaKategorisi>(k.ToString(), k));
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
        });

        if (_duzenlenecek is { } e1)
        {
            Text = $"Eşyayı düzenle - {e1.TakipNo}";
            btnKaydet.Text = "Güncelle";
            for (int i = 0; i < cmbKategori.Items.Count; i++)
                if ((cmbKategori.Items[i] as SecimOgesi<EsyaKategorisi>)?.Deger?.Id == e1.Kategori.Id)
                    cmbKategori.SelectedIndex = i;
            txtAd.Text = e1.Ad;
            txtAciklama.Text = e1.Aciklama;
            txtRenk.Text = e1.Renk;
            txtYer.Text = e1.BulunduguYer;
            txtBulan.Text = e1.BulanKisi;
            dtpTarih.Value = e1.BulunmaTarihi.Date;
            txtSeriNo.Text = e1.SeriNo ?? "";
            txtBelgeKimlik.Text = e1.BelgeKimlikNo ?? "";
        }
    }

    private EsyaKategorisi? SeciliKategori => (cmbKategori.SelectedItem as SecimOgesi<EsyaKategorisi>)?.Deger;

    private void cmbKategori_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var k = SeciliKategori;
        // Kategoriye göre ilgili alan açılır; kuralın kendisi BLL'de ve kategori sınıfındadır.
        txtSeriNo.Enabled = k is ElektronikKategori;
        txtBelgeKimlik.Enabled = k is KimlikBelgesiKategori;
        lblBelgeKimlik.Text = k is KimlikBelgesiKategori ? "Belgedeki T.C. no *" : "Belgedeki T.C. no";
        if (!txtSeriNo.Enabled) txtSeriNo.Clear();
        if (!txtBelgeKimlik.Enabled) txtBelgeKimlik.Clear();
        lblKategoriBilgi.Text = k is null ? "" : "Teslim şartı: " + k.TeslimSarti;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        var kategori = SeciliKategori;
        if (kategori is null)
        {
            MessageBox.Show(this, "Bir kategori seçin.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var esya = new BulunanEsya(kategori)
        {
            Id = _duzenlenecek?.Id ?? 0,
            Ad = txtAd.Text,
            Aciklama = txtAciklama.Text.Trim(),
            Renk = txtRenk.Text.Trim(),
            BulunduguYer = txtYer.Text,
            BulanKisi = txtBulan.Text.Trim(),
            BulunmaTarihi = dtpTarih.Value.Date,
            SeriNo = txtSeriNo.Text,
            BelgeKimlikNo = txtBelgeKimlik.Text
        };

        Arayuz.Guvenli(() =>
        {
            var sonuc = _duzenlenecek is null ? _servis.EsyaKaydet(esya) : _servis.EsyaGuncelle(esya);
            Arayuz.SonucuGoster(this, sonuc);
            if (sonuc.Basarili)
            {
                KaydedilenId = esya.Id;
                DialogResult = DialogResult.OK;
                Close();
            }
        });
    }
}
