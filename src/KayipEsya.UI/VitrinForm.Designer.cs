#nullable disable

namespace KayipEsya.UI;

partial class VitrinForm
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
        this.pnlMenu = new System.Windows.Forms.Panel();
        this.lblUygulama = new System.Windows.Forms.Label();
        this.lblAltBaslik = new System.Windows.Forms.Label();
        this.btnListe = new System.Windows.Forms.Button();
        this.btnBildir = new System.Windows.Forms.Button();
        this.btnSorgula = new System.Windows.Forms.Button();
        this.lblKaynak = new System.Windows.Forms.Label();
        this.btnBaglan = new System.Windows.Forms.Button();
        this.lblGorevliBilgi = new System.Windows.Forms.Label();
        this.btnGorevliGirisi = new System.Windows.Forms.Button();
        this.pnlIcerik = new System.Windows.Forms.Panel();
        this.lblBaslik = new System.Windows.Forms.Label();
        this.lblAciklama = new System.Windows.Forms.Label();
        this.txtArama = new System.Windows.Forms.TextBox();
        this.cmbKategori = new System.Windows.Forms.ComboBox();
        this.lblSayi = new System.Windows.Forms.Label();
        this.dgvEsyalar = new System.Windows.Forms.DataGridView();
        this.lblBos = new System.Windows.Forms.Label();
        this.pnlMenu.SuspendLayout();
        this.pnlIcerik.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvEsyalar)).BeginInit();
        this.SuspendLayout();
        //
        // pnlMenu
        //
        this.pnlMenu.Controls.Add(this.lblUygulama);
        this.pnlMenu.Controls.Add(this.lblAltBaslik);
        this.pnlMenu.Controls.Add(this.btnListe);
        this.pnlMenu.Controls.Add(this.btnBildir);
        this.pnlMenu.Controls.Add(this.btnSorgula);
        this.pnlMenu.Controls.Add(this.lblKaynak);
        this.pnlMenu.Controls.Add(this.btnBaglan);
        this.pnlMenu.Controls.Add(this.lblGorevliBilgi);
        this.pnlMenu.Controls.Add(this.btnGorevliGirisi);
        this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlMenu.Location = new System.Drawing.Point(0, 0);
        this.pnlMenu.Name = "pnlMenu";
        this.pnlMenu.Size = new System.Drawing.Size(210, 700);
        this.pnlMenu.TabIndex = 0;
        this.pnlMenu.Tag = "menu";
        //
        // lblUygulama
        //
        this.lblUygulama.Location = new System.Drawing.Point(16, 18);
        this.lblUygulama.Name = "lblUygulama";
        this.lblUygulama.Size = new System.Drawing.Size(185, 28);
        this.lblUygulama.Tag = "menuBaslik";
        this.lblUygulama.Text = "Kayıp Eşya Takip";
        //
        // lblAltBaslik
        //
        this.lblAltBaslik.Location = new System.Drawing.Point(17, 46);
        this.lblAltBaslik.Name = "lblAltBaslik";
        this.lblAltBaslik.Size = new System.Drawing.Size(185, 20);
        this.lblAltBaslik.Tag = "menuSoluk";
        this.lblAltBaslik.Text = "Kampüs kayıp eşya bürosu";
        //
        // btnListe
        //
        this.btnListe.Location = new System.Drawing.Point(10, 88);
        this.btnListe.Name = "btnListe";
        this.btnListe.Size = new System.Drawing.Size(190, 40);
        this.btnListe.TabIndex = 0;
        this.btnListe.Tag = "menu";
        this.btnListe.Text = "Bulunan eşyalar";
        this.btnListe.Click += new System.EventHandler(this.BtnListe_Click);
        //
        // btnBildir
        //
        this.btnBildir.Location = new System.Drawing.Point(10, 132);
        this.btnBildir.Name = "btnBildir";
        this.btnBildir.Size = new System.Drawing.Size(190, 40);
        this.btnBildir.TabIndex = 1;
        this.btnBildir.Tag = "menu";
        this.btnBildir.Text = "Kayıp eşya bildir";
        this.btnBildir.Click += new System.EventHandler(this.BtnBildir_Click);
        //
        // btnSorgula
        //
        this.btnSorgula.Location = new System.Drawing.Point(10, 176);
        this.btnSorgula.Name = "btnSorgula";
        this.btnSorgula.Size = new System.Drawing.Size(190, 40);
        this.btnSorgula.TabIndex = 2;
        this.btnSorgula.Tag = "menu";
        this.btnSorgula.Text = "İlanımı sorgula";
        this.btnSorgula.Click += new System.EventHandler(this.BtnSorgula_Click);
        //
        // lblKaynak
        //
        this.lblKaynak.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblKaynak.Location = new System.Drawing.Point(16, 508);
        this.lblKaynak.Name = "lblKaynak";
        this.lblKaynak.Size = new System.Drawing.Size(185, 40);
        this.lblKaynak.Tag = "menuSoluk";
        this.lblKaynak.Text = "";
        //
        // btnBaglan
        //
        this.btnBaglan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnBaglan.Location = new System.Drawing.Point(10, 550);
        this.btnBaglan.Name = "btnBaglan";
        this.btnBaglan.Size = new System.Drawing.Size(190, 34);
        this.btnBaglan.TabIndex = 4;
        this.btnBaglan.Tag = "menu";
        this.btnBaglan.Text = "Veritabanına bağlan";
        this.btnBaglan.Click += new System.EventHandler(this.BtnBaglan_Click);
        //
        // lblGorevliBilgi
        //
        this.lblGorevliBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblGorevliBilgi.Location = new System.Drawing.Point(16, 600);
        this.lblGorevliBilgi.Name = "lblGorevliBilgi";
        this.lblGorevliBilgi.Size = new System.Drawing.Size(185, 40);
        this.lblGorevliBilgi.Tag = "menuSoluk";
        this.lblGorevliBilgi.Text = "Eşya kaydı, teslim ve yönetim için:";
        //
        // btnGorevliGirisi
        //
        this.btnGorevliGirisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnGorevliGirisi.Location = new System.Drawing.Point(10, 644);
        this.btnGorevliGirisi.Name = "btnGorevliGirisi";
        this.btnGorevliGirisi.Size = new System.Drawing.Size(190, 40);
        this.btnGorevliGirisi.TabIndex = 3;
        this.btnGorevliGirisi.Tag = "birincil";
        this.btnGorevliGirisi.Text = "Görevli girişi";
        this.btnGorevliGirisi.Click += new System.EventHandler(this.BtnGorevliGirisi_Click);
        //
        // pnlIcerik
        //
        this.pnlIcerik.Controls.Add(this.lblBaslik);
        this.pnlIcerik.Controls.Add(this.lblAciklama);
        this.pnlIcerik.Controls.Add(this.txtArama);
        this.pnlIcerik.Controls.Add(this.cmbKategori);
        this.pnlIcerik.Controls.Add(this.lblSayi);
        this.pnlIcerik.Controls.Add(this.lblBos);
        this.pnlIcerik.Controls.Add(this.dgvEsyalar);
        this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIcerik.Location = new System.Drawing.Point(210, 0);
        this.pnlIcerik.Name = "pnlIcerik";
        this.pnlIcerik.Size = new System.Drawing.Size(830, 700);
        this.pnlIcerik.TabIndex = 1;
        //
        // lblBaslik
        //
        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Location = new System.Drawing.Point(24, 20);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Tag = "baslik";
        this.lblBaslik.Text = "Büroda bekleyen eşyalar";
        //
        // lblAciklama
        //
        this.lblAciklama.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblAciklama.Location = new System.Drawing.Point(24, 58);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Size = new System.Drawing.Size(780, 40);
        this.lblAciklama.Tag = "soluk";
        this.lblAciklama.Text = "Eşyanızı listede görüyorsanız kimliğinizle kayıp eşya bürosuna gelin; teslimde eşyayı tarif etmeniz istenir. Göremiyorsanız soldan kayıp ilanı bırakın, bulununca sizi arayalım.";
        //
        // txtArama
        //
        this.txtArama.Location = new System.Drawing.Point(24, 108);
        this.txtArama.Name = "txtArama";
        this.txtArama.PlaceholderText = "Ara: eşya adı, yer veya takip no (KE-0001)";
        this.txtArama.Size = new System.Drawing.Size(330, 23);
        this.txtArama.TabIndex = 0;
        this.txtArama.TextChanged += new System.EventHandler(this.FiltreDegisti);
        //
        // cmbKategori
        //
        this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategori.Location = new System.Drawing.Point(366, 108);
        this.cmbKategori.Name = "cmbKategori";
        this.cmbKategori.Size = new System.Drawing.Size(180, 23);
        this.cmbKategori.TabIndex = 1;
        this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.FiltreDegisti);
        //
        // lblSayi
        //
        this.lblSayi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblSayi.Location = new System.Drawing.Point(560, 111);
        this.lblSayi.Name = "lblSayi";
        this.lblSayi.Size = new System.Drawing.Size(244, 20);
        this.lblSayi.Tag = "soluk";
        this.lblSayi.Text = "";
        this.lblSayi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // dgvEsyalar
        //
        this.dgvEsyalar.AllowUserToAddRows = false;
        this.dgvEsyalar.AllowUserToDeleteRows = false;
        this.dgvEsyalar.AllowUserToResizeRows = false;
        this.dgvEsyalar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvEsyalar.AutoGenerateColumns = false;
        this.dgvEsyalar.Location = new System.Drawing.Point(24, 146);
        this.dgvEsyalar.MultiSelect = false;
        this.dgvEsyalar.Name = "dgvEsyalar";
        this.dgvEsyalar.ReadOnly = true;
        this.dgvEsyalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvEsyalar.Size = new System.Drawing.Size(780, 530);
        this.dgvEsyalar.TabIndex = 2;
        //
        // lblBos
        //
        this.lblBos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblBos.Location = new System.Drawing.Point(40, 220);
        this.lblBos.Name = "lblBos";
        this.lblBos.Size = new System.Drawing.Size(748, 60);
        this.lblBos.Tag = "bilgi";
        this.lblBos.Text = "Aramanıza uyan eşya yok. Kayıp ilanı bırakırsanız eşyanız gelince sizi arayalım.";
        this.lblBos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblBos.Visible = false;
        //
        // VitrinForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1040, 700);
        this.Controls.Add(this.pnlIcerik);
        this.Controls.Add(this.pnlMenu);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Name = "VitrinForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Kayıp Eşya Takip";
        this.Load += new System.EventHandler(this.VitrinForm_Load);
        this.pnlMenu.ResumeLayout(false);
        this.pnlIcerik.ResumeLayout(false);
        this.pnlIcerik.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvEsyalar)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlMenu;
    private System.Windows.Forms.Label lblUygulama;
    private System.Windows.Forms.Label lblAltBaslik;
    private System.Windows.Forms.Button btnListe;
    private System.Windows.Forms.Button btnBildir;
    private System.Windows.Forms.Button btnSorgula;
    private System.Windows.Forms.Label lblKaynak;
    private System.Windows.Forms.Button btnBaglan;
    private System.Windows.Forms.Label lblGorevliBilgi;
    private System.Windows.Forms.Button btnGorevliGirisi;
    private System.Windows.Forms.Panel pnlIcerik;
    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Label lblAciklama;
    private System.Windows.Forms.TextBox txtArama;
    private System.Windows.Forms.ComboBox cmbKategori;
    private System.Windows.Forms.Label lblSayi;
    private System.Windows.Forms.DataGridView dgvEsyalar;
    private System.Windows.Forms.Label lblBos;
}
