#nullable disable

namespace KayipEsya.UI;

partial class IlanKayitForm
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
        this.lblKategori = new System.Windows.Forms.Label();
        this.cmbKategori = new System.Windows.Forms.ComboBox();
        this.lblEsyaAdi = new System.Windows.Forms.Label();
        this.txtEsyaAdi = new System.Windows.Forms.TextBox();
        this.lblAciklama = new System.Windows.Forms.Label();
        this.txtAciklama = new System.Windows.Forms.TextBox();
        this.lblRenk = new System.Windows.Forms.Label();
        this.txtRenk = new System.Windows.Forms.TextBox();
        this.lblYer = new System.Windows.Forms.Label();
        this.txtYer = new System.Windows.Forms.TextBox();
        this.lblTarih = new System.Windows.Forms.Label();
        this.dtpTarih = new System.Windows.Forms.DateTimePicker();
        this.grpSahip = new System.Windows.Forms.GroupBox();
        this.lblSahip = new System.Windows.Forms.Label();
        this.txtSahip = new System.Windows.Forms.TextBox();
        this.lblTelefon = new System.Windows.Forms.Label();
        this.txtTelefon = new System.Windows.Forms.TextBox();
        this.lblKimlikNo = new System.Windows.Forms.Label();
        this.txtKimlikNo = new System.Windows.Forms.TextBox();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
        this.grpSahip.SuspendLayout();
        this.SuspendLayout();
        //
        // lblKategori
        //
        this.lblKategori.AutoSize = true;
        this.lblKategori.Location = new System.Drawing.Point(15, 18);
        this.lblKategori.Name = "lblKategori";
        this.lblKategori.Text = "Kategori *";
        //
        // cmbKategori
        //
        this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategori.Location = new System.Drawing.Point(150, 15);
        this.cmbKategori.Name = "cmbKategori";
        this.cmbKategori.Size = new System.Drawing.Size(300, 23);
        this.cmbKategori.TabIndex = 0;
        this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.CmbKategori_SelectedIndexChanged);
        //
        // lblEsyaAdi
        //
        this.lblEsyaAdi.AutoSize = true;
        this.lblEsyaAdi.Location = new System.Drawing.Point(15, 50);
        this.lblEsyaAdi.Name = "lblEsyaAdi";
        this.lblEsyaAdi.Text = "Kaybolan eşya *";
        //
        // txtEsyaAdi
        //
        this.txtEsyaAdi.Location = new System.Drawing.Point(150, 47);
        this.txtEsyaAdi.MaxLength = 100;
        this.txtEsyaAdi.Name = "txtEsyaAdi";
        this.txtEsyaAdi.Size = new System.Drawing.Size(300, 23);
        this.txtEsyaAdi.TabIndex = 1;
        //
        // lblAciklama
        //
        this.lblAciklama.AutoSize = true;
        this.lblAciklama.Location = new System.Drawing.Point(15, 82);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Text = "Açıklama";
        //
        // txtAciklama
        //
        this.txtAciklama.Location = new System.Drawing.Point(150, 79);
        this.txtAciklama.MaxLength = 500;
        this.txtAciklama.Multiline = true;
        this.txtAciklama.Name = "txtAciklama";
        this.txtAciklama.Size = new System.Drawing.Size(300, 50);
        this.txtAciklama.TabIndex = 2;
        //
        // lblRenk
        //
        this.lblRenk.AutoSize = true;
        this.lblRenk.Location = new System.Drawing.Point(15, 141);
        this.lblRenk.Name = "lblRenk";
        this.lblRenk.Text = "Renk";
        //
        // txtRenk
        //
        this.txtRenk.Location = new System.Drawing.Point(150, 138);
        this.txtRenk.MaxLength = 30;
        this.txtRenk.Name = "txtRenk";
        this.txtRenk.Size = new System.Drawing.Size(300, 23);
        this.txtRenk.TabIndex = 3;
        //
        // lblYer
        //
        this.lblYer.AutoSize = true;
        this.lblYer.Location = new System.Drawing.Point(15, 173);
        this.lblYer.Name = "lblYer";
        this.lblYer.Text = "Kaybettiği yer";
        //
        // txtYer
        //
        this.txtYer.Location = new System.Drawing.Point(150, 170);
        this.txtYer.MaxLength = 100;
        this.txtYer.Name = "txtYer";
        this.txtYer.Size = new System.Drawing.Size(300, 23);
        this.txtYer.TabIndex = 4;
        //
        // lblTarih
        //
        this.lblTarih.AutoSize = true;
        this.lblTarih.Location = new System.Drawing.Point(15, 205);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Text = "Kayıp tarihi *";
        //
        // dtpTarih
        //
        this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpTarih.Location = new System.Drawing.Point(150, 202);
        this.dtpTarih.Name = "dtpTarih";
        this.dtpTarih.Size = new System.Drawing.Size(150, 23);
        this.dtpTarih.TabIndex = 5;
        //
        // grpSahip
        //
        this.grpSahip.Controls.Add(this.lblSahip);
        this.grpSahip.Controls.Add(this.txtSahip);
        this.grpSahip.Controls.Add(this.lblTelefon);
        this.grpSahip.Controls.Add(this.txtTelefon);
        this.grpSahip.Controls.Add(this.lblKimlikNo);
        this.grpSahip.Controls.Add(this.txtKimlikNo);
        this.grpSahip.Location = new System.Drawing.Point(15, 238);
        this.grpSahip.Name = "grpSahip";
        this.grpSahip.Size = new System.Drawing.Size(435, 120);
        this.grpSahip.TabIndex = 6;
        this.grpSahip.TabStop = false;
        this.grpSahip.Text = "Eşyanın sahibi";
        //
        // lblSahip
        //
        this.lblSahip.AutoSize = true;
        this.lblSahip.Location = new System.Drawing.Point(10, 27);
        this.lblSahip.Name = "lblSahip";
        this.lblSahip.Text = "Ad soyad *";
        //
        // txtSahip
        //
        this.txtSahip.Location = new System.Drawing.Point(135, 24);
        this.txtSahip.MaxLength = 100;
        this.txtSahip.Name = "txtSahip";
        this.txtSahip.Size = new System.Drawing.Size(285, 23);
        this.txtSahip.TabIndex = 0;
        //
        // lblTelefon
        //
        this.lblTelefon.AutoSize = true;
        this.lblTelefon.Location = new System.Drawing.Point(10, 59);
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Text = "Telefon *";
        //
        // txtTelefon
        //
        this.txtTelefon.Location = new System.Drawing.Point(135, 56);
        this.txtTelefon.MaxLength = 20;
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.Size = new System.Drawing.Size(150, 23);
        this.txtTelefon.TabIndex = 1;
        //
        // lblKimlikNo
        //
        this.lblKimlikNo.AutoSize = true;
        this.lblKimlikNo.Location = new System.Drawing.Point(10, 91);
        this.lblKimlikNo.Name = "lblKimlikNo";
        this.lblKimlikNo.Text = "T.C. kimlik no";
        //
        // txtKimlikNo
        //
        this.txtKimlikNo.Location = new System.Drawing.Point(135, 88);
        this.txtKimlikNo.MaxLength = 11;
        this.txtKimlikNo.Name = "txtKimlikNo";
        this.txtKimlikNo.Size = new System.Drawing.Size(150, 23);
        this.txtKimlikNo.TabIndex = 2;
        //
        // btnKaydet
        //
        this.btnKaydet.Location = new System.Drawing.Point(250, 372);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new System.Drawing.Size(95, 32);
        this.btnKaydet.TabIndex = 7;
        this.btnKaydet.Tag = "birincil";
        this.btnKaydet.Text = "Kaydet";
        this.btnKaydet.UseVisualStyleBackColor = true;
        this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(355, 372);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(95, 32);
        this.btnIptal.TabIndex = 8;
        this.btnIptal.Text = "İptal";
        this.btnIptal.UseVisualStyleBackColor = true;
        //
        // IlanKayitForm
        //
        this.AcceptButton = this.btnKaydet;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(468, 418);
        this.Controls.Add(this.lblKategori);
        this.Controls.Add(this.cmbKategori);
        this.Controls.Add(this.lblEsyaAdi);
        this.Controls.Add(this.txtEsyaAdi);
        this.Controls.Add(this.lblAciklama);
        this.Controls.Add(this.txtAciklama);
        this.Controls.Add(this.lblRenk);
        this.Controls.Add(this.txtRenk);
        this.Controls.Add(this.lblYer);
        this.Controls.Add(this.txtYer);
        this.Controls.Add(this.lblTarih);
        this.Controls.Add(this.dtpTarih);
        this.Controls.Add(this.grpSahip);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.btnIptal);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "IlanKayitForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Yeni Kayıp İlanı";
        this.Load += new System.EventHandler(this.IlanKayitForm_Load);
        this.grpSahip.ResumeLayout(false);
        this.grpSahip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblKategori;
    private System.Windows.Forms.ComboBox cmbKategori;
    private System.Windows.Forms.Label lblEsyaAdi;
    private System.Windows.Forms.TextBox txtEsyaAdi;
    private System.Windows.Forms.Label lblAciklama;
    private System.Windows.Forms.TextBox txtAciklama;
    private System.Windows.Forms.Label lblRenk;
    private System.Windows.Forms.TextBox txtRenk;
    private System.Windows.Forms.Label lblYer;
    private System.Windows.Forms.TextBox txtYer;
    private System.Windows.Forms.Label lblTarih;
    private System.Windows.Forms.DateTimePicker dtpTarih;
    private System.Windows.Forms.GroupBox grpSahip;
    private System.Windows.Forms.Label lblSahip;
    private System.Windows.Forms.TextBox txtSahip;
    private System.Windows.Forms.Label lblTelefon;
    private System.Windows.Forms.TextBox txtTelefon;
    private System.Windows.Forms.Label lblKimlikNo;
    private System.Windows.Forms.TextBox txtKimlikNo;
    private System.Windows.Forms.Button btnKaydet;
    private System.Windows.Forms.Button btnIptal;
}
