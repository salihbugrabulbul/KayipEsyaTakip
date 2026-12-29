using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Eşyasını kaybeden kişi büroya geldiğinde ilanın kaydedildiği ekran.
/// Düzenlenecek ilan verilirse aynı form düzeltme için açılır.
/// </summary>
public partial class IlanKayitForm : Form
{
    private readonly IlanServisi _servis;
    private readonly KayipIlani? _duzenlenecek;

    public IlanKayitForm(IlanServisi servis, KayipIlani? duzenlenecek = null)
    {
        _servis = servis;
        _duzenlenecek = duzenlenecek;
        InitializeComponent();
        Tema.Uygula(this);
    }

    /// <summary>Kayıt başarılıysa ilanın Id'si; ilanlar sayfası bu satırı seçer.</summary>
    public int? KaydedilenId { get; private set; }

    private void IlanKayitForm_Load(object? sender, EventArgs e)
    {
        dtpTarih.Value = DateTime.Today;
        dtpTarih.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1); // ileri tarih seçilemesin

        Arayuz.Guvenli(() =>
        {
            foreach (var k in _servis.KategorileriGetir())
                cmbKategori.Items.Add(new SecimOgesi<EsyaKategorisi>(k.Ad, k));
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
        });

        if (_duzenlenecek is { } i1)
        {
            Text = $"İlanı düzenle - {i1.IlanNo}";
            btnKaydet.Text = "Güncelle";
            for (int i = 0; i < cmbKategori.Items.Count; i++)
                if ((cmbKategori.Items[i] as SecimOgesi<EsyaKategorisi>)?.Deger?.Id == i1.Kategori.Id)
                    cmbKategori.SelectedIndex = i;
            txtEsyaAdi.Text = i1.EsyaAdi;
            txtAciklama.Text = i1.Aciklama;
            txtRenk.Text = i1.Renk;
            txtYer.Text = i1.KaybettigiYer;
            dtpTarih.Value = i1.KayipTarihi.Date;
            txtSahip.Text = i1.SahipAdSoyad;
            txtTelefon.Text = i1.SahipTelefon;
            txtKimlikNo.Text = i1.SahipKimlikNo ?? "";
        }
    }

    private EsyaKategorisi? SeciliKategori => (cmbKategori.SelectedItem as SecimOgesi<EsyaKategorisi>)?.Deger;

    private void CmbKategori_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Kimlik belgesi ilanında T.C. no zorunludur (K12); kuralı servis denetler, burada yalnızca etiket değişir.
        lblKimlikNo.Text = SeciliKategori is KimlikBelgesiKategori ? "T.C. kimlik no *" : "T.C. kimlik no";
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        var kategori = SeciliKategori;
        if (kategori is null)
        {
            MessageBox.Show(this, "Bir kategori seçin.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var ilan = new KayipIlani(kategori)
        {
            Id = _duzenlenecek?.Id ?? 0,
            EsyaAdi = txtEsyaAdi.Text,
            Aciklama = txtAciklama.Text.Trim(),
            Renk = txtRenk.Text.Trim(),
            KaybettigiYer = txtYer.Text.Trim(),
            KayipTarihi = dtpTarih.Value.Date,
            SahipAdSoyad = txtSahip.Text,
            SahipTelefon = txtTelefon.Text,
            SahipKimlikNo = txtKimlikNo.Text
        };

        Arayuz.Guvenli(() =>
        {
            var sonuc = _duzenlenecek is null ? _servis.IlanKaydet(ilan) : _servis.IlanGuncelle(ilan);
            Arayuz.SonucuGoster(this, sonuc);
            if (sonuc.Basarili)
            {
                KaydedilenId = ilan.Id;
                DialogResult = DialogResult.OK;
                Close();
            }
        });
    }
}
