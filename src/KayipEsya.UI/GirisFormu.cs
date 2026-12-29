using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>Görevli girişi. Beş hatalı denemeden sonra uygulama kapanır.</summary>
public partial class GirisFormu : Form
{
    private const int EnFazlaDeneme = 5;

    private readonly GirisServisi _servis;
    private readonly bool _ornekVeri;
    private int _hataliDeneme;

    public GirisFormu(GirisServisi servis, bool ornekVeri)
    {
        _servis = servis;
        _ornekVeri = ornekVeri;
        InitializeComponent();
        Tema.Uygula(this);
    }

    /// <summary>Giriş başarılıysa oturum açan görevli.</summary>
    public Gorevli? Oturum { get; private set; }

    private void GirisFormu_Load(object? sender, EventArgs e)
    {
        if (_ornekVeri)
            lblOrnekHesaplar.Text = "Örnek hesaplar: yonetici / Yonetici123\ngorevli / Gorevli123";
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        IslemSonucu sonuc;
        Gorevli? gorevli;
        Cursor = Cursors.WaitCursor;
        try
        {
            sonuc = _servis.GirisYap(txtKullaniciAdi.Text, txtParola.Text, out gorevli);
        }
        catch (Exception)
        {
            lblMesaj.Text = "Veri tabanına ulaşılamadı. Bağlantıyı kontrol edin.";
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        if (sonuc.Basarili && gorevli is not null)
        {
            Oturum = gorevli;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        _hataliDeneme++;
        txtParola.Clear();
        txtParola.Focus();
        if (_hataliDeneme >= EnFazlaDeneme)
        {
            MessageBox.Show(this, "Çok sayıda hatalı deneme yapıldı. Uygulama kapanacak.", "Giriş",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.Cancel;
            Close();
            return;
        }
        lblMesaj.Text = $"{sonuc.Mesaj} (Kalan deneme: {EnFazlaDeneme - _hataliDeneme})";
    }
}
