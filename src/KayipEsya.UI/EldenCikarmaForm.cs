using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Saklama süresi dolan eşyanın elden çıkarılması. Tür listesinde yalnızca kategorinin izin verdiği
/// seçenekler görünür (çok biçimlilik: <see cref="EsyaKategorisi.IzinVerilenCikarmaTurleri"/>).
/// </summary>
public partial class EldenCikarmaForm : Form
{
    private readonly EsyaServisi _servis;
    private readonly BulunanEsya _esya;

    public EldenCikarmaForm(EsyaServisi servis, BulunanEsya esya)
    {
        _servis = servis;
        _esya = esya;
        InitializeComponent();
        Tema.Uygula(this);
    }

    private void EldenCikarmaForm_Load(object? sender, EventArgs e)
    {
        lblEsya.Text = $"{_esya.TakipNo} - {_esya.Ad}\n{_esya.Kategori.Ad}, bulunma: {_esya.BulunmaTarihi:dd.MM.yyyy}";
        lblSure.Text = _esya.SaklamaSuresiDolduMu(DateTime.Now)
            ? $"Saklama süresi {_esya.SaklamaBitisTarihi:dd.MM.yyyy} tarihinde doldu. Bu işlem geri alınamaz."
            : $"Saklama süresi {_esya.SaklamaBitisTarihi:dd.MM.yyyy} tarihinde doluyor. Bu tarihten önce elden çıkarılamaz.";

        foreach (var tur in _esya.Kategori.IzinVerilenCikarmaTurleri)
            cmbTur.Items.Add(new SecimOgesi<EldenCikarmaTuru?>(tur.Metin(), tur));
        if (cmbTur.Items.Count > 0) cmbTur.SelectedIndex = 0;
    }

    private void BtnEldenCikar_Click(object? sender, EventArgs e)
    {
        if ((cmbTur.SelectedItem as SecimOgesi<EldenCikarmaTuru?>)?.Deger is not EldenCikarmaTuru tur)
        {
            MessageBox.Show(this, "Yapılan işlemi seçin.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var onay = MessageBox.Show(this,
            $"{_esya.TakipNo} - {_esya.Ad} '{tur.Metin()}' olarak elden çıkarılacak.\nBu işlem geri alınamaz. Devam edilsin mi?",
            "Elden çıkarma onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (onay != DialogResult.Yes) return;

        Arayuz.Guvenli(() =>
        {
            var sonuc = _servis.EldenCikar(_esya.Id, tur, txtAciklama.Text);
            Arayuz.SonucuGoster(this, sonuc);
            if (sonuc.Basarili)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        });
    }
}
