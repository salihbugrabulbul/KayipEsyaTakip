using KayipEsya.BLL;

namespace KayipEsya.UI;

/// <summary>Oturumdaki görevlinin kendi parolasını değiştirdiği pencere (K18).</summary>
public partial class ParolaForm : Form
{
    private readonly GorevliServisi _servis;

    public ParolaForm(GorevliServisi servis)
    {
        _servis = servis;
        InitializeComponent();
        Tema.Uygula(this);
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        Arayuz.Guvenli(() =>
        {
            var sonuc = _servis.ParolaDegistir(txtEski.Text, txtYeni.Text, txtYeniTekrar.Text);
            Arayuz.SonucuGoster(this, sonuc);
            if (sonuc.Basarili)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                txtEski.Clear();
                txtEski.Focus();
            }
        });
    }
}
