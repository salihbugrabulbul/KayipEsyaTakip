#nullable disable

namespace KayipEsya.UI;

partial class BaglantiFormu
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
        this.lblSunucu = new System.Windows.Forms.Label();
        this.txtSunucu = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.lblVeritabani = new System.Windows.Forms.Label();
        this.txtVeritabani = new System.Windows.Forms.TextBox();
        this.lblKullanici = new System.Windows.Forms.Label();
        this.txtKullanici = new System.Windows.Forms.TextBox();
        this.lblParola = new System.Windows.Forms.Label();
        this.txtParola = new System.Windows.Forms.TextBox();
        this.btnSina = new System.Windows.Forms.Button();
        this.btnBaglan = new System.Windows.Forms.Button();
        this.btnOrnekVeri = new System.Windows.Forms.Button();
        this.lblMesaj = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        this.SuspendLayout();
        //
        // lblSunucu
        //
        this.lblSunucu.AutoSize = true;
        this.lblSunucu.Location = new System.Drawing.Point(15, 18);
        this.lblSunucu.Name = "lblSunucu";
        this.lblSunucu.Text = "Sunucu";
        //
        // txtSunucu
        //
        this.txtSunucu.Location = new System.Drawing.Point(130, 15);
        this.txtSunucu.Name = "txtSunucu";
        this.txtSunucu.Size = new System.Drawing.Size(295, 23);
        this.txtSunucu.TabIndex = 0;
        //
        // lblPort
        //
        this.lblPort.AutoSize = true;
        this.lblPort.Location = new System.Drawing.Point(15, 50);
        this.lblPort.Name = "lblPort";
        this.lblPort.Text = "Port";
        //
        // numPort
        //
        this.numPort.Location = new System.Drawing.Point(130, 47);
        this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numPort.Name = "numPort";
        this.numPort.Size = new System.Drawing.Size(90, 23);
        this.numPort.TabIndex = 1;
        this.numPort.Value = new decimal(new int[] { 3306, 0, 0, 0 });
        //
        // lblVeritabani
        //
        this.lblVeritabani.AutoSize = true;
        this.lblVeritabani.Location = new System.Drawing.Point(15, 82);
        this.lblVeritabani.Name = "lblVeritabani";
        this.lblVeritabani.Text = "Veritabanı";
        //
        // txtVeritabani
        //
        this.txtVeritabani.Location = new System.Drawing.Point(130, 79);
        this.txtVeritabani.Name = "txtVeritabani";
        this.txtVeritabani.Size = new System.Drawing.Size(295, 23);
        this.txtVeritabani.TabIndex = 2;
        //
        // lblKullanici
        //
        this.lblKullanici.AutoSize = true;
        this.lblKullanici.Location = new System.Drawing.Point(15, 114);
        this.lblKullanici.Name = "lblKullanici";
        this.lblKullanici.Text = "Kullanıcı";
        //
        // txtKullanici
        //
        this.txtKullanici.Location = new System.Drawing.Point(130, 111);
        this.txtKullanici.Name = "txtKullanici";
        this.txtKullanici.Size = new System.Drawing.Size(295, 23);
        this.txtKullanici.TabIndex = 3;
        //
        // lblParola
        //
        this.lblParola.AutoSize = true;
        this.lblParola.Location = new System.Drawing.Point(15, 146);
        this.lblParola.Name = "lblParola";
        this.lblParola.Text = "Parola";
        //
        // txtParola
        //
        this.txtParola.Location = new System.Drawing.Point(130, 143);
        this.txtParola.Name = "txtParola";
        this.txtParola.Size = new System.Drawing.Size(295, 23);
        this.txtParola.TabIndex = 4;
        this.txtParola.UseSystemPasswordChar = true;
        //
        // btnSina
        //
        this.btnSina.Location = new System.Drawing.Point(15, 185);
        this.btnSina.Name = "btnSina";
        this.btnSina.Size = new System.Drawing.Size(128, 36);
        this.btnSina.TabIndex = 5;
        this.btnSina.Text = "Bağlantıyı Sına";
        this.btnSina.UseVisualStyleBackColor = true;
        this.btnSina.Click += new System.EventHandler(this.BtnSina_Click);
        //
        // btnBaglan
        //
        this.btnBaglan.Location = new System.Drawing.Point(151, 185);
        this.btnBaglan.Name = "btnBaglan";
        this.btnBaglan.Size = new System.Drawing.Size(128, 36);
        this.btnBaglan.TabIndex = 6;
        this.btnBaglan.Tag = "birincil";
        this.btnBaglan.Text = "Bağlan";
        this.btnBaglan.UseVisualStyleBackColor = true;
        this.btnBaglan.Click += new System.EventHandler(this.BtnBaglan_Click);
        //
        // btnOrnekVeri
        //
        this.btnOrnekVeri.Location = new System.Drawing.Point(287, 185);
        this.btnOrnekVeri.Name = "btnOrnekVeri";
        this.btnOrnekVeri.Size = new System.Drawing.Size(138, 36);
        this.btnOrnekVeri.TabIndex = 7;
        this.btnOrnekVeri.Text = "Örnek veriyle çalış";
        this.btnOrnekVeri.UseVisualStyleBackColor = true;
        this.btnOrnekVeri.Click += new System.EventHandler(this.BtnOrnekVeri_Click);
        //
        // lblMesaj
        //
        this.lblMesaj.Location = new System.Drawing.Point(15, 232);
        this.lblMesaj.Name = "lblMesaj";
        this.lblMesaj.Size = new System.Drawing.Size(410, 96);
        this.lblMesaj.Text = "Bölüm sunucusunun bilgilerini girin. Sunucu yoksa örnek veriyle çalışabilirsiniz.";
        //
        // BaglantiFormu
        //
        this.AcceptButton = this.btnBaglan;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(440, 340);
        this.Controls.Add(this.lblSunucu);
        this.Controls.Add(this.txtSunucu);
        this.Controls.Add(this.lblPort);
        this.Controls.Add(this.numPort);
        this.Controls.Add(this.lblVeritabani);
        this.Controls.Add(this.txtVeritabani);
        this.Controls.Add(this.lblKullanici);
        this.Controls.Add(this.txtKullanici);
        this.Controls.Add(this.lblParola);
        this.Controls.Add(this.txtParola);
        this.Controls.Add(this.btnSina);
        this.Controls.Add(this.btnBaglan);
        this.Controls.Add(this.btnOrnekVeri);
        this.Controls.Add(this.lblMesaj);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "BaglantiFormu";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Kayıp Eşya Takip - Veritabanı Bağlantısı";
        this.Load += new System.EventHandler(this.BaglantiFormu_Load);
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblSunucu;
    private System.Windows.Forms.TextBox txtSunucu;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Label lblVeritabani;
    private System.Windows.Forms.TextBox txtVeritabani;
    private System.Windows.Forms.Label lblKullanici;
    private System.Windows.Forms.TextBox txtKullanici;
    private System.Windows.Forms.Label lblParola;
    private System.Windows.Forms.TextBox txtParola;
    private System.Windows.Forms.Button btnSina;
    private System.Windows.Forms.Button btnBaglan;
    private System.Windows.Forms.Button btnOrnekVeri;
    private System.Windows.Forms.Label lblMesaj;
}
