using KayipEsya.DAL;

namespace KayipEsya.UI;

/// <summary>
/// Açılışta bölüm MySQL sunucusunun bilgilerini alır (10. haftadaki katalog formu gibi).
/// Sunucu, port, veritabanı ve kullanıcı yerel baglanti.json dosyasından doldurulur.
/// Parola yalnızca bu ekranda girilir; hiçbir dosyaya yazılmaz.
/// </summary>
public partial class BaglantiFormu : Form
{
    public BaglantiFormu()
    {
        InitializeComponent();
        Tema.Uygula(this);
    }

    /// <summary>Kullanıcı bağlandığında veya örnek veriyi seçtiğinde uygulamanın kullanacağı depolar.</summary>
    public DepoSeti? Depolar { get; private set; }

    /// <summary>Örnek veriyle çalışılıyorsa giriş ekranı örnek hesapları gösterir.</summary>
    public bool OrnekVeriMi { get; private set; }

    private void BaglantiFormu_Load(object? sender, EventArgs e)
    {
        var ayar = BaglantiAyarlari.Oku();
        txtSunucu.Text = ayar.Sunucu;
        if (ayar.Port >= numPort.Minimum && ayar.Port <= numPort.Maximum)
            numPort.Value = ayar.Port;
        txtVeritabani.Text = ayar.Veritabani;
        txtKullanici.Text = ayar.Kullanici;

        // Bilgiler hazır geldiyse imleç doğrudan parolaya gitsin.
        if (txtSunucu.Text.Length > 0 && txtKullanici.Text.Length > 0)
            ActiveControl = txtParola;
    }

    private bool AlanlarDoluMu()
    {
        if (txtSunucu.Text.Trim().Length == 0 || txtVeritabani.Text.Trim().Length == 0 || txtKullanici.Text.Trim().Length == 0)
        {
            lblMesaj.Text = "Sunucu, veritabanı ve kullanıcı alanlarını doldurun.";
            return false;
        }
        return true;
    }

    // Parolada baştaki/sondaki boşluk geçerli olabilir; parolayı kırpmıyoruz.
    private MySqlBaglantisi BaglantiKur() =>
        MySqlBaglantisi.Kur(txtSunucu.Text.Trim(), (uint)numPort.Value, txtVeritabani.Text.Trim(), txtKullanici.Text.Trim(), txtParola.Text);

    private void BtnSina_Click(object? sender, EventArgs e)
    {
        if (!AlanlarDoluMu()) return;

        Cursor = Cursors.WaitCursor;
        try
        {
            var baglanti = BaglantiKur();
            lblMesaj.Text = baglanti.SslModu == MySqlConnector.MySqlSslMode.VerifyFull
                ? "Bağlantı başarılı. Devam etmek için Bağlan'a basın."
                : "Bağlantı başarılı (şifreli; sunucu sertifikası doğrulanamadı). Devam etmek için Bağlan'a basın.";
        }
        catch (Exception ex)
        {
            lblMesaj.Text = MySqlBaglantisi.HataAciklamasi(ex);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void BtnBaglan_Click(object? sender, EventArgs e)
    {
        if (!AlanlarDoluMu()) return;

        Cursor = Cursors.WaitCursor;
        DepoSeti depolar;
        try
        {
            depolar = DepoSeti.MySql(txtSunucu.Text.Trim(), (uint)numPort.Value, txtVeritabani.Text.Trim(),
                                     txtKullanici.Text.Trim(), txtParola.Text);
            // Bağlantının açılması tabloların kurulduğunu göstermez; her tabloyu bir kez okuyarak kontrol et.
            if (depolar.Esya.KategorileriListele().Count == 0)
            {
                lblMesaj.Text = "Bağlandı, ancak kategori tablosu boş. database/02_ornek_veri.sql betiğini çalıştırın.";
                return;
            }
            depolar.Ilan.Listele(null);
            depolar.Gorevli.KullaniciAdiylaGetir("");
        }
        catch (MySqlConnector.MySqlException ex) when (ex.ErrorCode == MySqlConnector.MySqlErrorCode.NoSuchTable)
        {
            lblMesaj.Text = "Bağlandı, ancak tablolar yok. Önce database/01_tablolar.sql ve 02_ornek_veri.sql betiklerini çalıştırın.";
            return;
        }
        catch (Exception ex)
        {
            lblMesaj.Text = MySqlBaglantisi.HataAciklamasi(ex);
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        Depolar = depolar;
        OrnekVeriMi = false;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnOrnekVeri_Click(object? sender, EventArgs e)
    {
        Depolar = DepoSeti.Bellek();
        OrnekVeriMi = true;
        DialogResult = DialogResult.OK;
        Close();
    }
}
