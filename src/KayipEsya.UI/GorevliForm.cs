using KayipEsya.BLL;
using KayipEsya.Entities;

namespace KayipEsya.UI;

/// <summary>Yöneticinin yeni görevli hesabı açtığı pencere. Kurallar GorevliServisi'ndedir (K15, K16).</summary>
public partial class GorevliForm : Form
{
    private readonly GorevliServisi _servis;

    public GorevliForm(GorevliServisi servis)
    {
        _servis = servis;
        InitializeComponent();
        Tema.Uygula(this);
        cmbRol.Items.Add(new SecimOgesi<GorevliRolu?>("Görevli", GorevliRolu.Gorevli));
        cmbRol.Items.Add(new SecimOgesi<GorevliRolu?>("Yönetici (elden çıkarma ve hesap yönetimi)", GorevliRolu.Yonetici));
        cmbRol.SelectedIndex = 0;
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        var rol = (cmbRol.SelectedItem as SecimOgesi<GorevliRolu?>)?.Deger ?? GorevliRolu.Gorevli;
        Arayuz.Guvenli(() =>
        {
            var sonuc = _servis.GorevliEkle(txtKullaniciAdi.Text, txtAdSoyad.Text, rol, txtParola.Text, txtParolaTekrar.Text);
            Arayuz.SonucuGoster(this, sonuc);
            if (sonuc.Basarili)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        });
    }
}
