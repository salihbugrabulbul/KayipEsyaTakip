#nullable disable

namespace KayipEsya.UI;

partial class GirisFormu
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblBaslik = new System.Windows.Forms.Label();
        this.lblKullaniciAdi = new System.Windows.Forms.Label();
        this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
        this.lblParola = new System.Windows.Forms.Label();
        this.txtParola = new System.Windows.Forms.TextBox();
        this.btnGiris = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
        this.lblMesaj = new System.Windows.Forms.Label();
        this.lblOrnekHesaplar = new System.Windows.Forms.Label();
        this.SuspendLayout();
        //
        // lblBaslik
        //
        this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblBaslik.Location = new System.Drawing.Point(15, 12);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Size = new System.Drawing.Size(330, 28);
        this.lblBaslik.Text = "Görevli Girişi";
        //
        // lblKullaniciAdi
        //
        this.lblKullaniciAdi.AutoSize = true;
        this.lblKullaniciAdi.Location = new System.Drawing.Point(15, 56);
        this.lblKullaniciAdi.Name = "lblKullaniciAdi";
        this.lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        this.txtKullaniciAdi.Location = new System.Drawing.Point(115, 53);
        this.txtKullaniciAdi.MaxLength = 30;
        this.txtKullaniciAdi.Name = "txtKullaniciAdi";
        this.txtKullaniciAdi.Size = new System.Drawing.Size(230, 23);
        this.txtKullaniciAdi.TabIndex = 0;
        //
        // lblParola
        //
        this.lblParola.AutoSize = true;
        this.lblParola.Location = new System.Drawing.Point(15, 88);
        this.lblParola.Name = "lblParola";
        this.lblParola.Text = "Parola";
        //
        // txtParola
        //
        this.txtParola.Location = new System.Drawing.Point(115, 85);
        this.txtParola.Name = "txtParola";
        this.txtParola.Size = new System.Drawing.Size(230, 23);
        this.txtParola.TabIndex = 1;
        this.txtParola.UseSystemPasswordChar = true;
        //
        // btnGiris
        //
        this.btnGiris.Location = new System.Drawing.Point(150, 122);
        this.btnGiris.Name = "btnGiris";
        this.btnGiris.Size = new System.Drawing.Size(95, 32);
        this.btnGiris.TabIndex = 2;
        this.btnGiris.Tag = "birincil";
        this.btnGiris.Text = "Giriş";
        this.btnGiris.UseVisualStyleBackColor = true;
        this.btnGiris.Click += new System.EventHandler(this.BtnGiris_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(250, 122);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(95, 32);
        this.btnIptal.TabIndex = 3;
        this.btnIptal.Text = "Çıkış";
        this.btnIptal.UseVisualStyleBackColor = true;
        //
        // lblMesaj
        //
        this.lblMesaj.ForeColor = System.Drawing.Color.Firebrick;
        this.lblMesaj.Location = new System.Drawing.Point(15, 162);
        this.lblMesaj.Name = "lblMesaj";
        this.lblMesaj.Size = new System.Drawing.Size(330, 36);
        this.lblMesaj.Text = "";
        //
        // lblOrnekHesaplar
        //
        this.lblOrnekHesaplar.ForeColor = System.Drawing.Color.DimGray;
        this.lblOrnekHesaplar.Location = new System.Drawing.Point(15, 200);
        this.lblOrnekHesaplar.Name = "lblOrnekHesaplar";
        this.lblOrnekHesaplar.Size = new System.Drawing.Size(330, 36);
        this.lblOrnekHesaplar.Text = "";
        //
        // GirisFormu
        //
        this.AcceptButton = this.btnGiris;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(362, 246);
        this.Controls.Add(this.lblBaslik);
        this.Controls.Add(this.lblKullaniciAdi);
        this.Controls.Add(this.txtKullaniciAdi);
        this.Controls.Add(this.lblParola);
        this.Controls.Add(this.txtParola);
        this.Controls.Add(this.btnGiris);
        this.Controls.Add(this.btnIptal);
        this.Controls.Add(this.lblMesaj);
        this.Controls.Add(this.lblOrnekHesaplar);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "GirisFormu";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Kayıp Eşya Takip - Giriş";
        this.Load += new System.EventHandler(this.GirisFormu_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Label lblKullaniciAdi;
    private System.Windows.Forms.TextBox txtKullaniciAdi;
    private System.Windows.Forms.Label lblParola;
    private System.Windows.Forms.TextBox txtParola;
    private System.Windows.Forms.Button btnGiris;
    private System.Windows.Forms.Button btnIptal;
    private System.Windows.Forms.Label lblMesaj;
    private System.Windows.Forms.Label lblOrnekHesaplar;
}
