#nullable disable

namespace KayipEsya.UI;

partial class AnaForm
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
        this.btnEsyalar = new System.Windows.Forms.Button();
        this.btnIlanlar = new System.Windows.Forms.Button();
        this.btnIstatistik = new System.Windows.Forms.Button();
        this.btnGorevliler = new System.Windows.Forms.Button();
        this.lblOturum = new System.Windows.Forms.Label();
        this.btnParola = new System.Windows.Forms.Button();
        this.btnCikis = new System.Windows.Forms.Button();
        this.pnlIcerik = new System.Windows.Forms.Panel();
        this.pnlMenu.SuspendLayout();
        this.SuspendLayout();
        //
        // pnlMenu
        //
        this.pnlMenu.Controls.Add(this.lblUygulama);
        this.pnlMenu.Controls.Add(this.lblAltBaslik);
        this.pnlMenu.Controls.Add(this.btnEsyalar);
        this.pnlMenu.Controls.Add(this.btnIlanlar);
        this.pnlMenu.Controls.Add(this.btnIstatistik);
        this.pnlMenu.Controls.Add(this.btnGorevliler);
        this.pnlMenu.Controls.Add(this.lblOturum);
        this.pnlMenu.Controls.Add(this.btnParola);
        this.pnlMenu.Controls.Add(this.btnCikis);
        this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlMenu.Location = new System.Drawing.Point(0, 0);
        this.pnlMenu.Name = "pnlMenu";
        this.pnlMenu.Size = new System.Drawing.Size(210, 740);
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
        // btnEsyalar
        //
        this.btnEsyalar.Location = new System.Drawing.Point(10, 88);
        this.btnEsyalar.Name = "btnEsyalar";
        this.btnEsyalar.Size = new System.Drawing.Size(190, 40);
        this.btnEsyalar.TabIndex = 1;
        this.btnEsyalar.Tag = "menu";
        this.btnEsyalar.Text = "Eşyalar";
        this.btnEsyalar.Click += new System.EventHandler(this.BtnEsyalar_Click);
        //
        // btnIlanlar
        //
        this.btnIlanlar.Location = new System.Drawing.Point(10, 132);
        this.btnIlanlar.Name = "btnIlanlar";
        this.btnIlanlar.Size = new System.Drawing.Size(190, 40);
        this.btnIlanlar.TabIndex = 2;
        this.btnIlanlar.Tag = "menu";
        this.btnIlanlar.Text = "Kayıp ilanları";
        this.btnIlanlar.Click += new System.EventHandler(this.BtnIlanlar_Click);
        //
        // btnIstatistik
        //
        this.btnIstatistik.Location = new System.Drawing.Point(10, 176);
        this.btnIstatistik.Name = "btnIstatistik";
        this.btnIstatistik.Size = new System.Drawing.Size(190, 40);
        this.btnIstatistik.TabIndex = 3;
        this.btnIstatistik.Tag = "menu";
        this.btnIstatistik.Text = "İstatistikler";
        this.btnIstatistik.Click += new System.EventHandler(this.BtnIstatistik_Click);
        //
        // btnGorevliler
        //
        this.btnGorevliler.Location = new System.Drawing.Point(10, 220);
        this.btnGorevliler.Name = "btnGorevliler";
        this.btnGorevliler.Size = new System.Drawing.Size(190, 40);
        this.btnGorevliler.TabIndex = 4;
        this.btnGorevliler.Tag = "menu";
        this.btnGorevliler.Text = "Görevliler";
        this.btnGorevliler.Click += new System.EventHandler(this.BtnGorevliler_Click);
        //
        // lblOturum
        //
        this.lblOturum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblOturum.Location = new System.Drawing.Point(16, 572);
        this.lblOturum.Name = "lblOturum";
        this.lblOturum.Size = new System.Drawing.Size(188, 76);
        this.lblOturum.Tag = "menuSoluk";
        this.lblOturum.Text = "";
        //
        // btnParola
        //
        this.btnParola.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnParola.Location = new System.Drawing.Point(10, 652);
        this.btnParola.Name = "btnParola";
        this.btnParola.Size = new System.Drawing.Size(190, 34);
        this.btnParola.TabIndex = 5;
        this.btnParola.Tag = "menu";
        this.btnParola.Text = "Parolamı değiştir";
        this.btnParola.Click += new System.EventHandler(this.BtnParola_Click);
        //
        // btnCikis
        //
        this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnCikis.Location = new System.Drawing.Point(10, 692);
        this.btnCikis.Name = "btnCikis";
        this.btnCikis.Size = new System.Drawing.Size(190, 34);
        this.btnCikis.TabIndex = 6;
        this.btnCikis.Tag = "menu";
        this.btnCikis.Text = "Oturumu kapat";
        this.btnCikis.Click += new System.EventHandler(this.BtnCikis_Click);
        //
        // pnlIcerik
        //
        this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIcerik.Location = new System.Drawing.Point(210, 0);
        this.pnlIcerik.Name = "pnlIcerik";
        this.pnlIcerik.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
        this.pnlIcerik.Size = new System.Drawing.Size(1010, 740);
        this.pnlIcerik.TabIndex = 1;
        //
        // AnaForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1220, 740);
        this.Controls.Add(this.pnlIcerik);
        this.Controls.Add(this.pnlMenu);
        this.MinimumSize = new System.Drawing.Size(1080, 700);
        this.Name = "AnaForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Kayıp Eşya Takip";
        this.Load += new System.EventHandler(this.AnaForm_Load);
        this.pnlMenu.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlMenu;
    private System.Windows.Forms.Label lblUygulama;
    private System.Windows.Forms.Label lblAltBaslik;
    private System.Windows.Forms.Button btnEsyalar;
    private System.Windows.Forms.Button btnIlanlar;
    private System.Windows.Forms.Button btnIstatistik;
    private System.Windows.Forms.Button btnGorevliler;
    private System.Windows.Forms.Label lblOturum;
    private System.Windows.Forms.Button btnParola;
    private System.Windows.Forms.Button btnCikis;
    private System.Windows.Forms.Panel pnlIcerik;
}
