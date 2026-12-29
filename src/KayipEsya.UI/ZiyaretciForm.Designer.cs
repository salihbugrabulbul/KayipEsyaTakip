#nullable disable

namespace KayipEsya.UI;

partial class ZiyaretciForm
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
        this.pnlBildir = new System.Windows.Forms.Panel();
        this.lblBildirBaslik = new System.Windows.Forms.Label();
        this.lblBildirAciklama = new System.Windows.Forms.Label();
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
        this.lblAdSoyad = new System.Windows.Forms.Label();
        this.txtAdSoyad = new System.Windows.Forms.TextBox();
        this.lblTelefon = new System.Windows.Forms.Label();
        this.txtTelefon = new System.Windows.Forms.TextBox();
        this.lblKimlikNo = new System.Windows.Forms.Label();
        this.txtKimlikNo = new System.Windows.Forms.TextBox();
        this.btnGonder = new System.Windows.Forms.Button();
        this.pnlSorgu = new System.Windows.Forms.Panel();
        this.lblSorguBaslik = new System.Windows.Forms.Label();
        this.lblSorguAciklama = new System.Windows.Forms.Label();
        this.lblIlanNo = new System.Windows.Forms.Label();
        this.txtIlanNo = new System.Windows.Forms.TextBox();
        this.lblSorguTelefon = new System.Windows.Forms.Label();
        this.txtSorguTelefon = new System.Windows.Forms.TextBox();
        this.btnSorgula = new System.Windows.Forms.Button();
        this.lblSonuc = new System.Windows.Forms.Label();
        this.btnKapat = new System.Windows.Forms.Button();
        this.pnlBildir.SuspendLayout();
        this.pnlSorgu.SuspendLayout();
        this.SuspendLayout();
        //
        // pnlBildir
        //
        this.pnlBildir.Controls.Add(this.lblBildirBaslik);
        this.pnlBildir.Controls.Add(this.lblBildirAciklama);
        this.pnlBildir.Controls.Add(this.lblKategori);
        this.pnlBildir.Controls.Add(this.cmbKategori);
        this.pnlBildir.Controls.Add(this.lblEsyaAdi);
        this.pnlBildir.Controls.Add(this.txtEsyaAdi);
        this.pnlBildir.Controls.Add(this.lblAciklama);
        this.pnlBildir.Controls.Add(this.txtAciklama);
        this.pnlBildir.Controls.Add(this.lblRenk);
        this.pnlBildir.Controls.Add(this.txtRenk);
        this.pnlBildir.Controls.Add(this.lblYer);
        this.pnlBildir.Controls.Add(this.txtYer);
        this.pnlBildir.Controls.Add(this.lblTarih);
        this.pnlBildir.Controls.Add(this.dtpTarih);
        this.pnlBildir.Controls.Add(this.lblAdSoyad);
        this.pnlBildir.Controls.Add(this.txtAdSoyad);
        this.pnlBildir.Controls.Add(this.lblTelefon);
        this.pnlBildir.Controls.Add(this.txtTelefon);
        this.pnlBildir.Controls.Add(this.lblKimlikNo);
        this.pnlBildir.Controls.Add(this.txtKimlikNo);
        this.pnlBildir.Controls.Add(this.btnGonder);
        this.pnlBildir.Location = new System.Drawing.Point(16, 16);
        this.pnlBildir.Name = "pnlBildir";
        this.pnlBildir.Size = new System.Drawing.Size(480, 490);
        this.pnlBildir.TabIndex = 0;
        this.pnlBildir.Tag = "kart";
        //
        // lblBildirBaslik
        //
        this.lblBildirBaslik.AutoSize = true;
        this.lblBildirBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblBildirBaslik.Location = new System.Drawing.Point(18, 14);
        this.lblBildirBaslik.Name = "lblBildirBaslik";
        this.lblBildirBaslik.Text = "Kayıp eşyamı bildir";
        //
        // lblBildirAciklama
        //
        this.lblBildirAciklama.Location = new System.Drawing.Point(18, 44);
        this.lblBildirAciklama.Name = "lblBildirAciklama";
        this.lblBildirAciklama.Size = new System.Drawing.Size(444, 34);
        this.lblBildirAciklama.Tag = "soluk";
        this.lblBildirAciklama.Text = "Bilgileriniz büroya getirilen eşyalarla karşılaştırılır. Eşyanız bulunursa sizi arayacağız.";
        //
        // lblKategori
        //
        this.lblKategori.AutoSize = true;
        this.lblKategori.Location = new System.Drawing.Point(18, 89);
        this.lblKategori.Name = "lblKategori";
        this.lblKategori.Text = "Ne kaybettiniz? *";
        //
        // cmbKategori
        //
        this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategori.Location = new System.Drawing.Point(152, 86);
        this.cmbKategori.Name = "cmbKategori";
        this.cmbKategori.Size = new System.Drawing.Size(310, 23);
        this.cmbKategori.TabIndex = 0;
        this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.CmbKategori_SelectedIndexChanged);
        //
        // lblEsyaAdi
        //
        this.lblEsyaAdi.AutoSize = true;
        this.lblEsyaAdi.Location = new System.Drawing.Point(18, 123);
        this.lblEsyaAdi.Name = "lblEsyaAdi";
        this.lblEsyaAdi.Text = "Eşyanın adı *";
        //
        // txtEsyaAdi
        //
        this.txtEsyaAdi.Location = new System.Drawing.Point(152, 120);
        this.txtEsyaAdi.MaxLength = 100;
        this.txtEsyaAdi.Name = "txtEsyaAdi";
        this.txtEsyaAdi.PlaceholderText = "ör. cüzdan, telefon, öğrenci kartı";
        this.txtEsyaAdi.Size = new System.Drawing.Size(310, 23);
        this.txtEsyaAdi.TabIndex = 1;
        //
        // lblAciklama
        //
        this.lblAciklama.AutoSize = true;
        this.lblAciklama.Location = new System.Drawing.Point(18, 157);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Text = "Tarif";
        //
        // txtAciklama
        //
        this.txtAciklama.Location = new System.Drawing.Point(152, 154);
        this.txtAciklama.MaxLength = 500;
        this.txtAciklama.Multiline = true;
        this.txtAciklama.Name = "txtAciklama";
        this.txtAciklama.PlaceholderText = "Marka, içindekiler, ayırt edici işaretler...";
        this.txtAciklama.Size = new System.Drawing.Size(310, 50);
        this.txtAciklama.TabIndex = 2;
        //
        // lblRenk
        //
        this.lblRenk.AutoSize = true;
        this.lblRenk.Location = new System.Drawing.Point(18, 217);
        this.lblRenk.Name = "lblRenk";
        this.lblRenk.Text = "Renk";
        //
        // txtRenk
        //
        this.txtRenk.Location = new System.Drawing.Point(152, 214);
        this.txtRenk.MaxLength = 30;
        this.txtRenk.Name = "txtRenk";
        this.txtRenk.Size = new System.Drawing.Size(310, 23);
        this.txtRenk.TabIndex = 3;
        //
        // lblYer
        //
        this.lblYer.AutoSize = true;
        this.lblYer.Location = new System.Drawing.Point(18, 251);
        this.lblYer.Name = "lblYer";
        this.lblYer.Text = "Nerede kaybettiniz?";
        //
        // txtYer
        //
        this.txtYer.Location = new System.Drawing.Point(152, 248);
        this.txtYer.MaxLength = 100;
        this.txtYer.Name = "txtYer";
        this.txtYer.Size = new System.Drawing.Size(310, 23);
        this.txtYer.TabIndex = 4;
        //
        // lblTarih
        //
        this.lblTarih.AutoSize = true;
        this.lblTarih.Location = new System.Drawing.Point(18, 285);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Text = "Ne zaman? *";
        //
        // dtpTarih
        //
        this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpTarih.Location = new System.Drawing.Point(152, 282);
        this.dtpTarih.Name = "dtpTarih";
        this.dtpTarih.Size = new System.Drawing.Size(150, 23);
        this.dtpTarih.TabIndex = 5;
        //
        // lblAdSoyad
        //
        this.lblAdSoyad.AutoSize = true;
        this.lblAdSoyad.Location = new System.Drawing.Point(18, 323);
        this.lblAdSoyad.Name = "lblAdSoyad";
        this.lblAdSoyad.Text = "Adınız soyadınız *";
        //
        // txtAdSoyad
        //
        this.txtAdSoyad.Location = new System.Drawing.Point(152, 320);
        this.txtAdSoyad.MaxLength = 100;
        this.txtAdSoyad.Name = "txtAdSoyad";
        this.txtAdSoyad.Size = new System.Drawing.Size(310, 23);
        this.txtAdSoyad.TabIndex = 6;
        //
        // lblTelefon
        //
        this.lblTelefon.AutoSize = true;
        this.lblTelefon.Location = new System.Drawing.Point(18, 357);
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Text = "Telefonunuz *";
        //
        // txtTelefon
        //
        this.txtTelefon.Location = new System.Drawing.Point(152, 354);
        this.txtTelefon.MaxLength = 20;
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.PlaceholderText = "05xx xxx xx xx";
        this.txtTelefon.Size = new System.Drawing.Size(150, 23);
        this.txtTelefon.TabIndex = 7;
        //
        // lblKimlikNo
        //
        this.lblKimlikNo.AutoSize = true;
        this.lblKimlikNo.Location = new System.Drawing.Point(18, 391);
        this.lblKimlikNo.Name = "lblKimlikNo";
        this.lblKimlikNo.Text = "T.C. kimlik no";
        //
        // txtKimlikNo
        //
        this.txtKimlikNo.Location = new System.Drawing.Point(152, 388);
        this.txtKimlikNo.MaxLength = 11;
        this.txtKimlikNo.Name = "txtKimlikNo";
        this.txtKimlikNo.Size = new System.Drawing.Size(150, 23);
        this.txtKimlikNo.TabIndex = 8;
        //
        // btnGonder
        //
        this.btnGonder.Location = new System.Drawing.Point(152, 432);
        this.btnGonder.Name = "btnGonder";
        this.btnGonder.Size = new System.Drawing.Size(310, 40);
        this.btnGonder.TabIndex = 9;
        this.btnGonder.Tag = "birincil";
        this.btnGonder.Text = "Bildirimi gönder";
        this.btnGonder.Click += new System.EventHandler(this.BtnGonder_Click);
        //
        // pnlSorgu
        //
        this.pnlSorgu.Controls.Add(this.lblSorguBaslik);
        this.pnlSorgu.Controls.Add(this.lblSorguAciklama);
        this.pnlSorgu.Controls.Add(this.lblIlanNo);
        this.pnlSorgu.Controls.Add(this.txtIlanNo);
        this.pnlSorgu.Controls.Add(this.lblSorguTelefon);
        this.pnlSorgu.Controls.Add(this.txtSorguTelefon);
        this.pnlSorgu.Controls.Add(this.btnSorgula);
        this.pnlSorgu.Controls.Add(this.lblSonuc);
        this.pnlSorgu.Controls.Add(this.btnKapat);
        this.pnlSorgu.Location = new System.Drawing.Point(508, 16);
        this.pnlSorgu.Name = "pnlSorgu";
        this.pnlSorgu.Size = new System.Drawing.Size(296, 490);
        this.pnlSorgu.TabIndex = 1;
        this.pnlSorgu.Tag = "kart";
        //
        // lblSorguBaslik
        //
        this.lblSorguBaslik.AutoSize = true;
        this.lblSorguBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblSorguBaslik.Location = new System.Drawing.Point(18, 14);
        this.lblSorguBaslik.Name = "lblSorguBaslik";
        this.lblSorguBaslik.Text = "Eşyam bulundu mu?";
        //
        // lblSorguAciklama
        //
        this.lblSorguAciklama.Location = new System.Drawing.Point(18, 44);
        this.lblSorguAciklama.Name = "lblSorguAciklama";
        this.lblSorguAciklama.Size = new System.Drawing.Size(260, 34);
        this.lblSorguAciklama.Tag = "soluk";
        this.lblSorguAciklama.Text = "İlan numaranız ve ilanda verdiğiniz telefonla durumu öğrenin.";
        //
        // lblIlanNo
        //
        this.lblIlanNo.AutoSize = true;
        this.lblIlanNo.Location = new System.Drawing.Point(18, 88);
        this.lblIlanNo.Name = "lblIlanNo";
        this.lblIlanNo.Text = "İlan numarası";
        //
        // txtIlanNo
        //
        this.txtIlanNo.Location = new System.Drawing.Point(18, 108);
        this.txtIlanNo.MaxLength = 12;
        this.txtIlanNo.Name = "txtIlanNo";
        this.txtIlanNo.PlaceholderText = "KI-0001";
        this.txtIlanNo.Size = new System.Drawing.Size(260, 23);
        this.txtIlanNo.TabIndex = 0;
        //
        // lblSorguTelefon
        //
        this.lblSorguTelefon.AutoSize = true;
        this.lblSorguTelefon.Location = new System.Drawing.Point(18, 142);
        this.lblSorguTelefon.Name = "lblSorguTelefon";
        this.lblSorguTelefon.Text = "Telefon";
        //
        // txtSorguTelefon
        //
        this.txtSorguTelefon.Location = new System.Drawing.Point(18, 162);
        this.txtSorguTelefon.MaxLength = 20;
        this.txtSorguTelefon.Name = "txtSorguTelefon";
        this.txtSorguTelefon.Size = new System.Drawing.Size(260, 23);
        this.txtSorguTelefon.TabIndex = 1;
        //
        // btnSorgula
        //
        this.btnSorgula.Location = new System.Drawing.Point(18, 198);
        this.btnSorgula.Name = "btnSorgula";
        this.btnSorgula.Size = new System.Drawing.Size(260, 38);
        this.btnSorgula.TabIndex = 2;
        this.btnSorgula.Text = "Sorgula";
        this.btnSorgula.Click += new System.EventHandler(this.BtnSorgula_Click);
        //
        // lblSonuc
        //
        this.lblSonuc.Location = new System.Drawing.Point(18, 248);
        this.lblSonuc.Name = "lblSonuc";
        this.lblSonuc.Size = new System.Drawing.Size(260, 176);
        this.lblSonuc.Tag = "bilgi";
        this.lblSonuc.Text = "";
        this.lblSonuc.Visible = false;
        //
        // btnKapat
        //
        this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnKapat.Location = new System.Drawing.Point(18, 436);
        this.btnKapat.Name = "btnKapat";
        this.btnKapat.Size = new System.Drawing.Size(260, 36);
        this.btnKapat.TabIndex = 3;
        this.btnKapat.Text = "Kapat";
        //
        // ZiyaretciForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnKapat;
        this.ClientSize = new System.Drawing.Size(820, 522);
        this.Controls.Add(this.pnlBildir);
        this.Controls.Add(this.pnlSorgu);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ZiyaretciForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Kayıp Eşya Bürosu - Ziyaretçi";
        this.Load += new System.EventHandler(this.ZiyaretciForm_Load);
        this.pnlBildir.ResumeLayout(false);
        this.pnlBildir.PerformLayout();
        this.pnlSorgu.ResumeLayout(false);
        this.pnlSorgu.PerformLayout();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlBildir;
    private System.Windows.Forms.Label lblBildirBaslik;
    private System.Windows.Forms.Label lblBildirAciklama;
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
    private System.Windows.Forms.Label lblAdSoyad;
    private System.Windows.Forms.TextBox txtAdSoyad;
    private System.Windows.Forms.Label lblTelefon;
    private System.Windows.Forms.TextBox txtTelefon;
    private System.Windows.Forms.Label lblKimlikNo;
    private System.Windows.Forms.TextBox txtKimlikNo;
    private System.Windows.Forms.Button btnGonder;
    private System.Windows.Forms.Panel pnlSorgu;
    private System.Windows.Forms.Label lblSorguBaslik;
    private System.Windows.Forms.Label lblSorguAciklama;
    private System.Windows.Forms.Label lblIlanNo;
    private System.Windows.Forms.TextBox txtIlanNo;
    private System.Windows.Forms.Label lblSorguTelefon;
    private System.Windows.Forms.TextBox txtSorguTelefon;
    private System.Windows.Forms.Button btnSorgula;
    private System.Windows.Forms.Label lblSonuc;
    private System.Windows.Forms.Button btnKapat;
}
