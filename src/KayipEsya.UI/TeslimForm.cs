using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>
/// Eşyayı almaya gelen kişinin bilgilerinin girildiği ekran.
/// Teslim reddedilirse form açık kalır ve görevli açıklamayı görür; kayıt "Bekliyor" kalır.
/// </summary>
public partial class TeslimForm : Form
{
    private readonly EsyaServisi _servis;
    private readonly BulunanEsya _esya;
    private readonly TeslimBilgisi? _onBilgi;

    /// <param name="onBilgi">Eşya bir kayıp ilanıyla eşleştiyse ilan sahibinin bilgileri; alanlar bunlarla doldurulur.</param>
    public TeslimForm(EsyaServisi servis, BulunanEsya esya, TeslimBilgisi? onBilgi = null)
    {
        _servis = servis;
        _esya = esya;
        _onBilgi = onBilgi;
        InitializeComponent();
        Tema.Uygula(this);
    }

    private void TeslimForm_Load(object? sender, EventArgs e)
    {
        lblEsya.Text = $"{_esya.TakipNo} - {_esya.Ad}\n{_esya.Kategori.Ad}, bulunduğu yer: {_esya.BulunduguYer}";
        // Çok biçimlilik: şart metni seçili eşyanın kategori türüne göre değişir.
        lblSart.Text = "Teslim şartı: " + _esya.Kategori.TeslimSarti;

        // Seri numarası yalnızca kayıtlı seri numarası olan elektronik eşyada sorulur.
        // Kayıttaki seri numarası görevliye gösterilmez; kişiden istenir.
        bool seriSorulur = _esya.Kategori is ElektronikKategori && !string.IsNullOrWhiteSpace(_esya.SeriNo);
        txtSeriNo.Enabled = seriSorulur;
        lblSeriNo.Enabled = seriSorulur;

        if (_onBilgi is not null)
        {
            // İlandaki bilgiler yalnızca kolaylık içindir; teslim şartı yine kategoriye göre denetlenir.
            txtAdSoyad.Text = _onBilgi.AdSoyad;
            txtTelefon.Text = _onBilgi.Telefon;
            txtKimlikNo.Text = _onBilgi.KimlikNo;
            lblSart.Text += "\nBilgiler eşleşen kayıp ilanından dolduruldu; kişinin kimliğini kontrol edin.";
        }
    }

    private void btnTeslimEt_Click(object? sender, EventArgs e)
    {
        var bilgi = new TeslimBilgisi
        {
            AdSoyad = txtAdSoyad.Text,
            KimlikNo = txtKimlikNo.Text,
            Telefon = txtTelefon.Text,
            EsyaTarifi = txtTarif.Text,
            SeriNo = txtSeriNo.Text
        };

        Arayuz.Guvenli(() =>
        {
            var sonuc = _servis.TeslimEt(_esya.Id, bilgi);
            Arayuz.SonucuGoster(this, sonuc);
            if (sonuc.Basarili)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        });
    }
}
