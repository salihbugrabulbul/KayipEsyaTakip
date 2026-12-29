#nullable disable

namespace KayipEsya.UI;

partial class IlanlarSayfasi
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
        this.btnYeniIlan = new System.Windows.Forms.Button();
        this.cmbDurum = new System.Windows.Forms.ComboBox();
        this.btnDuzenle = new System.Windows.Forms.Button();
        this.btnKapat = new System.Windows.Forms.Button();
        this.dgvIlanlar = new System.Windows.Forms.DataGridView();
        this.lblAdaylar = new System.Windows.Forms.Label();
        this.dgvAdaylar = new System.Windows.Forms.DataGridView();
        this.pnlDetay = new System.Windows.Forms.Panel();
        this.lblDetayBaslik = new System.Windows.Forms.Label();
        this.lblDetay = new System.Windows.Forms.Label();
        this.btnEslestir = new System.Windows.Forms.Button();
        this.btnTeslimEt = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvIlanlar)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvAdaylar)).BeginInit();
        this.pnlDetay.SuspendLayout();
        this.SuspendLayout();
        //
        // lblBaslik
        //
        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Location = new System.Drawing.Point(0, 0);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Tag = "baslik";
        this.lblBaslik.Text = "Kayıp ilanları";
        //
        // btnYeniIlan
        //
        this.btnYeniIlan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnYeniIlan.Location = new System.Drawing.Point(820, 0);
        this.btnYeniIlan.Name = "btnYeniIlan";
        this.btnYeniIlan.Size = new System.Drawing.Size(150, 38);
        this.btnYeniIlan.TabIndex = 0;
        this.btnYeniIlan.Tag = "birincil";
        this.btnYeniIlan.Text = "+  Yeni ilan";
        this.btnYeniIlan.Click += new System.EventHandler(this.BtnYeniIlan_Click);
        //
        // cmbDurum
        //
        this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDurum.Location = new System.Drawing.Point(0, 56);
        this.cmbDurum.Name = "cmbDurum";
        this.cmbDurum.Size = new System.Drawing.Size(170, 23);
        this.cmbDurum.TabIndex = 1;
        this.cmbDurum.SelectedIndexChanged += new System.EventHandler(this.CmbDurum_SelectedIndexChanged);
        //
        // btnDuzenle
        //
        this.btnDuzenle.Location = new System.Drawing.Point(182, 52);
        this.btnDuzenle.Name = "btnDuzenle";
        this.btnDuzenle.Size = new System.Drawing.Size(110, 31);
        this.btnDuzenle.TabIndex = 2;
        this.btnDuzenle.Text = "Düzenle";
        this.btnDuzenle.Click += new System.EventHandler(this.BtnDuzenle_Click);
        //
        // btnKapat
        //
        this.btnKapat.Location = new System.Drawing.Point(300, 52);
        this.btnKapat.Name = "btnKapat";
        this.btnKapat.Size = new System.Drawing.Size(120, 31);
        this.btnKapat.TabIndex = 3;
        this.btnKapat.Tag = "tehlike";
        this.btnKapat.Text = "İlanı kapat";
        this.btnKapat.Click += new System.EventHandler(this.BtnKapat_Click);
        //
        // dgvIlanlar
        //
        this.dgvIlanlar.AllowUserToAddRows = false;
        this.dgvIlanlar.AllowUserToDeleteRows = false;
        this.dgvIlanlar.AllowUserToResizeRows = false;
        this.dgvIlanlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvIlanlar.AutoGenerateColumns = false;
        this.dgvIlanlar.Location = new System.Drawing.Point(0, 96);
        this.dgvIlanlar.MultiSelect = false;
        this.dgvIlanlar.Name = "dgvIlanlar";
        this.dgvIlanlar.ReadOnly = true;
        this.dgvIlanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvIlanlar.Size = new System.Drawing.Size(970, 250);
        this.dgvIlanlar.TabIndex = 4;
        this.dgvIlanlar.SelectionChanged += new System.EventHandler(this.DgvIlanlar_SelectionChanged);
        //
        // lblAdaylar
        //
        this.lblAdaylar.AutoSize = true;
        this.lblAdaylar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblAdaylar.Location = new System.Drawing.Point(0, 362);
        this.lblAdaylar.Name = "lblAdaylar";
        this.lblAdaylar.Text = "Bu ilana benzeyen, büroda bekleyen eşyalar";
        //
        // dgvAdaylar
        //
        this.dgvAdaylar.AllowUserToAddRows = false;
        this.dgvAdaylar.AllowUserToDeleteRows = false;
        this.dgvAdaylar.AllowUserToResizeRows = false;
        this.dgvAdaylar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvAdaylar.AutoGenerateColumns = false;
        this.dgvAdaylar.Location = new System.Drawing.Point(0, 392);
        this.dgvAdaylar.MultiSelect = false;
        this.dgvAdaylar.Name = "dgvAdaylar";
        this.dgvAdaylar.ReadOnly = true;
        this.dgvAdaylar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvAdaylar.Size = new System.Drawing.Size(646, 316);
        this.dgvAdaylar.TabIndex = 5;
        //
        // pnlDetay
        //
        this.pnlDetay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlDetay.Controls.Add(this.lblDetayBaslik);
        this.pnlDetay.Controls.Add(this.lblDetay);
        this.pnlDetay.Controls.Add(this.btnEslestir);
        this.pnlDetay.Controls.Add(this.btnTeslimEt);
        this.pnlDetay.Location = new System.Drawing.Point(658, 362);
        this.pnlDetay.Name = "pnlDetay";
        this.pnlDetay.Size = new System.Drawing.Size(312, 346);
        this.pnlDetay.TabIndex = 6;
        this.pnlDetay.Tag = "kart";
        //
        // lblDetayBaslik
        //
        this.lblDetayBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblDetayBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblDetayBaslik.Location = new System.Drawing.Point(18, 16);
        this.lblDetayBaslik.Name = "lblDetayBaslik";
        this.lblDetayBaslik.Size = new System.Drawing.Size(276, 50);
        this.lblDetayBaslik.Text = "Bir ilan seçin";
        //
        // lblDetay
        //
        this.lblDetay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblDetay.Location = new System.Drawing.Point(18, 70);
        this.lblDetay.Name = "lblDetay";
        this.lblDetay.Size = new System.Drawing.Size(276, 170);
        this.lblDetay.Tag = "soluk";
        this.lblDetay.Text = "";
        //
        // btnEslestir
        //
        this.btnEslestir.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.btnEslestir.Location = new System.Drawing.Point(18, 250);
        this.btnEslestir.Name = "btnEslestir";
        this.btnEslestir.Size = new System.Drawing.Size(276, 40);
        this.btnEslestir.TabIndex = 0;
        this.btnEslestir.Tag = "birincil";
        this.btnEslestir.Text = "Seçili eşyayla eşleştir";
        this.btnEslestir.Click += new System.EventHandler(this.BtnEslestir_Click);
        //
        // btnTeslimEt
        //
        this.btnTeslimEt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.btnTeslimEt.Location = new System.Drawing.Point(18, 296);
        this.btnTeslimEt.Name = "btnTeslimEt";
        this.btnTeslimEt.Size = new System.Drawing.Size(276, 40);
        this.btnTeslimEt.TabIndex = 1;
        this.btnTeslimEt.Tag = "basari";
        this.btnTeslimEt.Text = "Eşleşen eşyayı sahibine teslim et";
        this.btnTeslimEt.Click += new System.EventHandler(this.BtnTeslimEt_Click);
        //
        // IlanlarSayfasi
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.lblBaslik);
        this.Controls.Add(this.btnYeniIlan);
        this.Controls.Add(this.cmbDurum);
        this.Controls.Add(this.btnDuzenle);
        this.Controls.Add(this.btnKapat);
        this.Controls.Add(this.dgvIlanlar);
        this.Controls.Add(this.lblAdaylar);
        this.Controls.Add(this.dgvAdaylar);
        this.Controls.Add(this.pnlDetay);
        this.Name = "IlanlarSayfasi";
        this.Size = new System.Drawing.Size(970, 708);
        ((System.ComponentModel.ISupportInitialize)(this.dgvIlanlar)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvAdaylar)).EndInit();
        this.pnlDetay.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Button btnYeniIlan;
    private System.Windows.Forms.ComboBox cmbDurum;
    private System.Windows.Forms.Button btnDuzenle;
    private System.Windows.Forms.Button btnKapat;
    private System.Windows.Forms.DataGridView dgvIlanlar;
    private System.Windows.Forms.Label lblAdaylar;
    private System.Windows.Forms.DataGridView dgvAdaylar;
    private System.Windows.Forms.Panel pnlDetay;
    private System.Windows.Forms.Label lblDetayBaslik;
    private System.Windows.Forms.Label lblDetay;
    private System.Windows.Forms.Button btnEslestir;
    private System.Windows.Forms.Button btnTeslimEt;
}
