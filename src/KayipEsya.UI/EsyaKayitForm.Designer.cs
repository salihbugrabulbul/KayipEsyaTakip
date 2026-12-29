#nullable disable

namespace KayipEsya.UI;

partial class EsyaKayitForm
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
        this.lblKategoriBilgi = new System.Windows.Forms.Label();
        this.lblAd = new System.Windows.Forms.Label();
        this.txtAd = new System.Windows.Forms.TextBox();
        this.lblAciklama = new System.Windows.Forms.Label();
        this.txtAciklama = new System.Windows.Forms.TextBox();
        this.lblRenk = new System.Windows.Forms.Label();
        this.txtRenk = new System.Windows.Forms.TextBox();
        this.lblYer = new System.Windows.Forms.Label();
        this.txtYer = new System.Windows.Forms.TextBox();
        this.lblBulan = new System.Windows.Forms.Label();
        this.txtBulan = new System.Windows.Forms.TextBox();
        this.lblTarih = new System.Windows.Forms.Label();
        this.dtpTarih = new System.Windows.Forms.DateTimePicker();
        this.lblSeriNo = new System.Windows.Forms.Label();
        this.txtSeriNo = new System.Windows.Forms.TextBox();
        this.lblBelgeKimlik = new System.Windows.Forms.Label();
        this.txtBelgeKimlik = new System.Windows.Forms.TextBox();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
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
        this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.cmbKategori_SelectedIndexChanged);
        //
        // lblKategoriBilgi
        //
        this.lblKategoriBilgi.ForeColor = System.Drawing.Color.DimGray;
        this.lblKategoriBilgi.Location = new System.Drawing.Point(150, 42);
        this.lblKategoriBilgi.Name = "lblKategoriBilgi";
        this.lblKategoriBilgi.Size = new System.Drawing.Size(300, 34);
        this.lblKategoriBilgi.Text = "";
        //
        // lblAd
        //
        this.lblAd.AutoSize = true;
        this.lblAd.Location = new System.Drawing.Point(15, 85);
        this.lblAd.Name = "lblAd";
        this.lblAd.Text = "Eşya adı *";
        //
        // txtAd
        //
        this.txtAd.Location = new System.Drawing.Point(150, 82);
        this.txtAd.MaxLength = 100;
        this.txtAd.Name = "txtAd";
        this.txtAd.Size = new System.Drawing.Size(300, 23);
        this.txtAd.TabIndex = 1;
        //
        // lblAciklama
        //
        this.lblAciklama.AutoSize = true;
        this.lblAciklama.Location = new System.Drawing.Point(15, 117);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Text = "Açıklama";
        //
        // txtAciklama
        //
        this.txtAciklama.Location = new System.Drawing.Point(150, 114);
        this.txtAciklama.MaxLength = 500;
        this.txtAciklama.Multiline = true;
        this.txtAciklama.Name = "txtAciklama";
        this.txtAciklama.Size = new System.Drawing.Size(300, 60);
        this.txtAciklama.TabIndex = 2;
        //
        // lblRenk
        //
        this.lblRenk.AutoSize = true;
        this.lblRenk.Location = new System.Drawing.Point(15, 186);
        this.lblRenk.Name = "lblRenk";
        this.lblRenk.Text = "Renk";
        //
        // txtRenk
        //
        this.txtRenk.Location = new System.Drawing.Point(150, 183);
        this.txtRenk.MaxLength = 30;
        this.txtRenk.Name = "txtRenk";
        this.txtRenk.Size = new System.Drawing.Size(300, 23);
        this.txtRenk.TabIndex = 3;
        //
        // lblYer
        //
        this.lblYer.AutoSize = true;
        this.lblYer.Location = new System.Drawing.Point(15, 218);
        this.lblYer.Name = "lblYer";
        this.lblYer.Text = "Bulunduğu yer *";
        //
        // txtYer
        //
        this.txtYer.Location = new System.Drawing.Point(150, 215);
        this.txtYer.MaxLength = 100;
        this.txtYer.Name = "txtYer";
        this.txtYer.Size = new System.Drawing.Size(300, 23);
        this.txtYer.TabIndex = 4;
        //
        // lblBulan
        //
        this.lblBulan.AutoSize = true;
        this.lblBulan.Location = new System.Drawing.Point(15, 250);
        this.lblBulan.Name = "lblBulan";
        this.lblBulan.Text = "Bulan / getiren";
        //
        // txtBulan
        //
        this.txtBulan.Location = new System.Drawing.Point(150, 247);
        this.txtBulan.MaxLength = 100;
        this.txtBulan.Name = "txtBulan";
        this.txtBulan.Size = new System.Drawing.Size(300, 23);
        this.txtBulan.TabIndex = 5;
        //
        // lblTarih
        //
        this.lblTarih.AutoSize = true;
        this.lblTarih.Location = new System.Drawing.Point(15, 282);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Text = "Bulunma tarihi *";
        //
        // dtpTarih
        //
        this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpTarih.Location = new System.Drawing.Point(150, 279);
        this.dtpTarih.Name = "dtpTarih";
        this.dtpTarih.Size = new System.Drawing.Size(150, 23);
        this.dtpTarih.TabIndex = 6;
        //
        // lblSeriNo
        //
        this.lblSeriNo.AutoSize = true;
        this.lblSeriNo.Location = new System.Drawing.Point(15, 314);
        this.lblSeriNo.Name = "lblSeriNo";
        this.lblSeriNo.Text = "Seri no (elektronik)";
        //
        // txtSeriNo
        //
        this.txtSeriNo.Location = new System.Drawing.Point(150, 311);
        this.txtSeriNo.MaxLength = 50;
        this.txtSeriNo.Name = "txtSeriNo";
        this.txtSeriNo.Size = new System.Drawing.Size(300, 23);
        this.txtSeriNo.TabIndex = 7;
        //
        // lblBelgeKimlik
        //
        this.lblBelgeKimlik.AutoSize = true;
        this.lblBelgeKimlik.Location = new System.Drawing.Point(15, 346);
        this.lblBelgeKimlik.Name = "lblBelgeKimlik";
        this.lblBelgeKimlik.Text = "Belgedeki T.C. no";
        //
        // txtBelgeKimlik
        //
        this.txtBelgeKimlik.Location = new System.Drawing.Point(150, 343);
        this.txtBelgeKimlik.MaxLength = 11;
        this.txtBelgeKimlik.Name = "txtBelgeKimlik";
        this.txtBelgeKimlik.Size = new System.Drawing.Size(150, 23);
        this.txtBelgeKimlik.TabIndex = 8;
        //
        // btnKaydet
        //
        this.btnKaydet.Location = new System.Drawing.Point(250, 385);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new System.Drawing.Size(95, 32);
        this.btnKaydet.TabIndex = 9;
        this.btnKaydet.Tag = "birincil";
        this.btnKaydet.Text = "Kaydet";
        this.btnKaydet.UseVisualStyleBackColor = true;
        this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(355, 385);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(95, 32);
        this.btnIptal.TabIndex = 10;
        this.btnIptal.Text = "İptal";
        this.btnIptal.UseVisualStyleBackColor = true;
        //
        // EsyaKayitForm
        //
        this.AcceptButton = this.btnKaydet;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(470, 432);
        this.Controls.Add(this.lblKategori);
        this.Controls.Add(this.cmbKategori);
        this.Controls.Add(this.lblKategoriBilgi);
        this.Controls.Add(this.lblAd);
        this.Controls.Add(this.txtAd);
        this.Controls.Add(this.lblAciklama);
        this.Controls.Add(this.txtAciklama);
        this.Controls.Add(this.lblRenk);
        this.Controls.Add(this.txtRenk);
        this.Controls.Add(this.lblYer);
        this.Controls.Add(this.txtYer);
        this.Controls.Add(this.lblBulan);
        this.Controls.Add(this.txtBulan);
        this.Controls.Add(this.lblTarih);
        this.Controls.Add(this.dtpTarih);
        this.Controls.Add(this.lblSeriNo);
        this.Controls.Add(this.txtSeriNo);
        this.Controls.Add(this.lblBelgeKimlik);
        this.Controls.Add(this.txtBelgeKimlik);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.btnIptal);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "EsyaKayitForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Bulunan Eşya Kaydı";
        this.Load += new System.EventHandler(this.EsyaKayitForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblKategori;
    private System.Windows.Forms.ComboBox cmbKategori;
    private System.Windows.Forms.Label lblKategoriBilgi;
    private System.Windows.Forms.Label lblAd;
    private System.Windows.Forms.TextBox txtAd;
    private System.Windows.Forms.Label lblAciklama;
    private System.Windows.Forms.TextBox txtAciklama;
    private System.Windows.Forms.Label lblRenk;
    private System.Windows.Forms.TextBox txtRenk;
    private System.Windows.Forms.Label lblYer;
    private System.Windows.Forms.TextBox txtYer;
    private System.Windows.Forms.Label lblBulan;
    private System.Windows.Forms.TextBox txtBulan;
    private System.Windows.Forms.Label lblTarih;
    private System.Windows.Forms.DateTimePicker dtpTarih;
    private System.Windows.Forms.Label lblSeriNo;
    private System.Windows.Forms.TextBox txtSeriNo;
    private System.Windows.Forms.Label lblBelgeKimlik;
    private System.Windows.Forms.TextBox txtBelgeKimlik;
    private System.Windows.Forms.Button btnKaydet;
    private System.Windows.Forms.Button btnIptal;
}
