#nullable disable

namespace KayipEsya.UI;

partial class GorevliForm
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
        this.lblAdSoyad = new System.Windows.Forms.Label();
        this.txtAdSoyad = new System.Windows.Forms.TextBox();
        this.lblKullaniciAdi = new System.Windows.Forms.Label();
        this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
        this.lblRol = new System.Windows.Forms.Label();
        this.cmbRol = new System.Windows.Forms.ComboBox();
        this.lblParola = new System.Windows.Forms.Label();
        this.txtParola = new System.Windows.Forms.TextBox();
        this.lblParolaTekrar = new System.Windows.Forms.Label();
        this.txtParolaTekrar = new System.Windows.Forms.TextBox();
        this.lblIpucu = new System.Windows.Forms.Label();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblAdSoyad
        //
        this.lblAdSoyad.AutoSize = true;
        this.lblAdSoyad.Location = new System.Drawing.Point(18, 22);
        this.lblAdSoyad.Name = "lblAdSoyad";
        this.lblAdSoyad.Text = "Ad soyad *";
        //
        // txtAdSoyad
        //
        this.txtAdSoyad.Location = new System.Drawing.Point(140, 19);
        this.txtAdSoyad.MaxLength = 100;
        this.txtAdSoyad.Name = "txtAdSoyad";
        this.txtAdSoyad.Size = new System.Drawing.Size(260, 23);
        this.txtAdSoyad.TabIndex = 0;
        //
        // lblKullaniciAdi
        //
        this.lblKullaniciAdi.AutoSize = true;
        this.lblKullaniciAdi.Location = new System.Drawing.Point(18, 56);
        this.lblKullaniciAdi.Name = "lblKullaniciAdi";
        this.lblKullaniciAdi.Text = "Kullanıcı adı *";
        //
        // txtKullaniciAdi
        //
        this.txtKullaniciAdi.Location = new System.Drawing.Point(140, 53);
        this.txtKullaniciAdi.MaxLength = 30;
        this.txtKullaniciAdi.Name = "txtKullaniciAdi";
        this.txtKullaniciAdi.Size = new System.Drawing.Size(260, 23);
        this.txtKullaniciAdi.TabIndex = 1;
        //
        // lblRol
        //
        this.lblRol.AutoSize = true;
        this.lblRol.Location = new System.Drawing.Point(18, 90);
        this.lblRol.Name = "lblRol";
        this.lblRol.Text = "Rol *";
        //
        // cmbRol
        //
        this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRol.Location = new System.Drawing.Point(140, 87);
        this.cmbRol.Name = "cmbRol";
        this.cmbRol.Size = new System.Drawing.Size(260, 23);
        this.cmbRol.TabIndex = 2;
        //
        // lblParola
        //
        this.lblParola.AutoSize = true;
        this.lblParola.Location = new System.Drawing.Point(18, 124);
        this.lblParola.Name = "lblParola";
        this.lblParola.Text = "Parola *";
        //
        // txtParola
        //
        this.txtParola.Location = new System.Drawing.Point(140, 121);
        this.txtParola.Name = "txtParola";
        this.txtParola.Size = new System.Drawing.Size(260, 23);
        this.txtParola.TabIndex = 3;
        this.txtParola.UseSystemPasswordChar = true;
        //
        // lblParolaTekrar
        //
        this.lblParolaTekrar.AutoSize = true;
        this.lblParolaTekrar.Location = new System.Drawing.Point(18, 158);
        this.lblParolaTekrar.Name = "lblParolaTekrar";
        this.lblParolaTekrar.Text = "Parola (tekrar) *";
        //
        // txtParolaTekrar
        //
        this.txtParolaTekrar.Location = new System.Drawing.Point(140, 155);
        this.txtParolaTekrar.Name = "txtParolaTekrar";
        this.txtParolaTekrar.Size = new System.Drawing.Size(260, 23);
        this.txtParolaTekrar.TabIndex = 4;
        this.txtParolaTekrar.UseSystemPasswordChar = true;
        //
        // lblIpucu
        //
        this.lblIpucu.Location = new System.Drawing.Point(18, 190);
        this.lblIpucu.Name = "lblIpucu";
        this.lblIpucu.Size = new System.Drawing.Size(382, 48);
        this.lblIpucu.Tag = "soluk";
        this.lblIpucu.Text = "Kullanıcı adı: 3-30 karakter, küçük harf, rakam, nokta, alt çizgi (ör. ali.veli).\nParola: en az 8 karakter, en az bir harf ve bir rakam.";
        //
        // btnKaydet
        //
        this.btnKaydet.Location = new System.Drawing.Point(196, 248);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new System.Drawing.Size(100, 36);
        this.btnKaydet.TabIndex = 5;
        this.btnKaydet.Tag = "birincil";
        this.btnKaydet.Text = "Ekle";
        this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(302, 248);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(98, 36);
        this.btnIptal.TabIndex = 6;
        this.btnIptal.Text = "İptal";
        //
        // GorevliForm
        //
        this.AcceptButton = this.btnKaydet;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(420, 300);
        this.Controls.Add(this.lblAdSoyad);
        this.Controls.Add(this.txtAdSoyad);
        this.Controls.Add(this.lblKullaniciAdi);
        this.Controls.Add(this.txtKullaniciAdi);
        this.Controls.Add(this.lblRol);
        this.Controls.Add(this.cmbRol);
        this.Controls.Add(this.lblParola);
        this.Controls.Add(this.txtParola);
        this.Controls.Add(this.lblParolaTekrar);
        this.Controls.Add(this.txtParolaTekrar);
        this.Controls.Add(this.lblIpucu);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.btnIptal);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "GorevliForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Yeni görevli";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblAdSoyad;
    private System.Windows.Forms.TextBox txtAdSoyad;
    private System.Windows.Forms.Label lblKullaniciAdi;
    private System.Windows.Forms.TextBox txtKullaniciAdi;
    private System.Windows.Forms.Label lblRol;
    private System.Windows.Forms.ComboBox cmbRol;
    private System.Windows.Forms.Label lblParola;
    private System.Windows.Forms.TextBox txtParola;
    private System.Windows.Forms.Label lblParolaTekrar;
    private System.Windows.Forms.TextBox txtParolaTekrar;
    private System.Windows.Forms.Label lblIpucu;
    private System.Windows.Forms.Button btnKaydet;
    private System.Windows.Forms.Button btnIptal;
}
