#nullable disable

namespace KayipEsya.UI;

partial class EsyalarSayfasi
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
        this.lblSayi = new System.Windows.Forms.Label();
        this.btnYeniEsya = new System.Windows.Forms.Button();
        this.tlpKartlar = new System.Windows.Forms.TableLayoutPanel();
        this.txtAra = new System.Windows.Forms.TextBox();
        this.cmbKategori = new System.Windows.Forms.ComboBox();
        this.cmbDurum = new System.Windows.Forms.ComboBox();
        this.chkSuresiDolanlar = new System.Windows.Forms.CheckBox();
        this.btnTemizle = new System.Windows.Forms.Button();
        this.dgvEsyalar = new System.Windows.Forms.DataGridView();
        this.pnlDetay = new System.Windows.Forms.Panel();
        this.lblDetayBaslik = new System.Windows.Forms.Label();
        this.lblDetay = new System.Windows.Forms.Label();
        this.lblIlanBilgi = new System.Windows.Forms.Label();
        this.btnTeslimEt = new System.Windows.Forms.Button();
        this.btnDuzenle = new System.Windows.Forms.Button();
        this.btnEldenCikar = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvEsyalar)).BeginInit();
        this.pnlDetay.SuspendLayout();
        this.SuspendLayout();
        //
        // lblBaslik
        //
        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Location = new System.Drawing.Point(0, 0);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Tag = "baslik";
        this.lblBaslik.Text = "Eşyalar";
        //
        // lblSayi
        //
        this.lblSayi.AutoSize = true;
        this.lblSayi.Location = new System.Drawing.Point(110, 12);
        this.lblSayi.Name = "lblSayi";
        this.lblSayi.Tag = "soluk";
        this.lblSayi.Text = "";
        //
        // btnYeniEsya
        //
        this.btnYeniEsya.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnYeniEsya.Location = new System.Drawing.Point(820, 0);
        this.btnYeniEsya.Name = "btnYeniEsya";
        this.btnYeniEsya.Size = new System.Drawing.Size(150, 38);
        this.btnYeniEsya.TabIndex = 0;
        this.btnYeniEsya.Tag = "birincil";
        this.btnYeniEsya.Text = "+  Yeni eşya";
        this.btnYeniEsya.Click += new System.EventHandler(this.BtnYeniEsya_Click);
        //
        // tlpKartlar
        //
        this.tlpKartlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.tlpKartlar.ColumnCount = 4;
        this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKartlar.Location = new System.Drawing.Point(0, 52);
        this.tlpKartlar.Name = "tlpKartlar";
        this.tlpKartlar.RowCount = 1;
        this.tlpKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpKartlar.Size = new System.Drawing.Size(970, 78);
        this.tlpKartlar.TabIndex = 1;
        //
        // txtAra
        //
        this.txtAra.Location = new System.Drawing.Point(0, 148);
        this.txtAra.Name = "txtAra";
        this.txtAra.PlaceholderText = "Ara: takip no (KE-0001), eşya, renk, yer...";
        this.txtAra.Size = new System.Drawing.Size(340, 23);
        this.txtAra.TabIndex = 2;
        this.txtAra.TextChanged += new System.EventHandler(this.FiltreDegisti);
        //
        // cmbKategori
        //
        this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategori.Location = new System.Drawing.Point(352, 148);
        this.cmbKategori.Name = "cmbKategori";
        this.cmbKategori.Size = new System.Drawing.Size(170, 23);
        this.cmbKategori.TabIndex = 3;
        this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.FiltreDegisti);
        //
        // cmbDurum
        //
        this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDurum.Location = new System.Drawing.Point(532, 148);
        this.cmbDurum.Name = "cmbDurum";
        this.cmbDurum.Size = new System.Drawing.Size(150, 23);
        this.cmbDurum.TabIndex = 4;
        this.cmbDurum.SelectedIndexChanged += new System.EventHandler(this.FiltreDegisti);
        //
        // chkSuresiDolanlar
        //
        this.chkSuresiDolanlar.AutoSize = true;
        this.chkSuresiDolanlar.Location = new System.Drawing.Point(696, 150);
        this.chkSuresiDolanlar.Name = "chkSuresiDolanlar";
        this.chkSuresiDolanlar.TabIndex = 5;
        this.chkSuresiDolanlar.Text = "Yalnızca süresi dolanlar";
        this.chkSuresiDolanlar.CheckedChanged += new System.EventHandler(this.FiltreDegisti);
        //
        // btnTemizle
        //
        this.btnTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnTemizle.Location = new System.Drawing.Point(880, 144);
        this.btnTemizle.Name = "btnTemizle";
        this.btnTemizle.Size = new System.Drawing.Size(90, 31);
        this.btnTemizle.TabIndex = 6;
        this.btnTemizle.Text = "Temizle";
        this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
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
        this.dgvEsyalar.Location = new System.Drawing.Point(0, 188);
        this.dgvEsyalar.MultiSelect = false;
        this.dgvEsyalar.Name = "dgvEsyalar";
        this.dgvEsyalar.ReadOnly = true;
        this.dgvEsyalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvEsyalar.Size = new System.Drawing.Size(646, 520);
        this.dgvEsyalar.TabIndex = 7;
        this.dgvEsyalar.SelectionChanged += new System.EventHandler(this.DgvEsyalar_SelectionChanged);
        this.dgvEsyalar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvEsyalar_CellDoubleClick);
        //
        // pnlDetay
        //
        this.pnlDetay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlDetay.Controls.Add(this.lblDetayBaslik);
        this.pnlDetay.Controls.Add(this.lblDetay);
        this.pnlDetay.Controls.Add(this.lblIlanBilgi);
        this.pnlDetay.Controls.Add(this.btnTeslimEt);
        this.pnlDetay.Controls.Add(this.btnDuzenle);
        this.pnlDetay.Controls.Add(this.btnEldenCikar);
        this.pnlDetay.Location = new System.Drawing.Point(658, 188);
        this.pnlDetay.Name = "pnlDetay";
        this.pnlDetay.Size = new System.Drawing.Size(312, 520);
        this.pnlDetay.TabIndex = 8;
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
        this.lblDetayBaslik.Text = "Bir eşya seçin";
        //
        // lblDetay
        //
        this.lblDetay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblDetay.Location = new System.Drawing.Point(18, 70);
        this.lblDetay.Name = "lblDetay";
        this.lblDetay.Size = new System.Drawing.Size(276, 236);
        this.lblDetay.Tag = "soluk";
        this.lblDetay.Text = "Ayrıntıları görmek için listeden bir eşya seçin.";
        //
        // lblIlanBilgi
        //
        this.lblIlanBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblIlanBilgi.Cursor = System.Windows.Forms.Cursors.Hand;
        this.lblIlanBilgi.Location = new System.Drawing.Point(18, 312);
        this.lblIlanBilgi.Name = "lblIlanBilgi";
        this.lblIlanBilgi.Size = new System.Drawing.Size(276, 62);
        this.lblIlanBilgi.Tag = "bilgi";
        this.lblIlanBilgi.Text = "";
        this.lblIlanBilgi.Visible = false;
        this.lblIlanBilgi.Click += new System.EventHandler(this.LblIlanBilgi_Click);
        //
        // btnTeslimEt
        //
        this.btnTeslimEt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.btnTeslimEt.Location = new System.Drawing.Point(18, 384);
        this.btnTeslimEt.Name = "btnTeslimEt";
        this.btnTeslimEt.Size = new System.Drawing.Size(276, 40);
        this.btnTeslimEt.TabIndex = 0;
        this.btnTeslimEt.Tag = "basari";
        this.btnTeslimEt.Text = "Sahibine teslim et";
        this.btnTeslimEt.Click += new System.EventHandler(this.BtnTeslimEt_Click);
        //
        // btnDuzenle
        //
        this.btnDuzenle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.btnDuzenle.Location = new System.Drawing.Point(18, 430);
        this.btnDuzenle.Name = "btnDuzenle";
        this.btnDuzenle.Size = new System.Drawing.Size(276, 36);
        this.btnDuzenle.TabIndex = 1;
        this.btnDuzenle.Text = "Düzenle";
        this.btnDuzenle.Click += new System.EventHandler(this.BtnDuzenle_Click);
        //
        // btnEldenCikar
        //
        this.btnEldenCikar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.btnEldenCikar.Location = new System.Drawing.Point(18, 472);
        this.btnEldenCikar.Name = "btnEldenCikar";
        this.btnEldenCikar.Size = new System.Drawing.Size(276, 36);
        this.btnEldenCikar.TabIndex = 2;
        this.btnEldenCikar.Tag = "tehlike";
        this.btnEldenCikar.Text = "Elden çıkar";
        this.btnEldenCikar.Click += new System.EventHandler(this.BtnEldenCikar_Click);
        //
        // EsyalarSayfasi
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.lblBaslik);
        this.Controls.Add(this.lblSayi);
        this.Controls.Add(this.btnYeniEsya);
        this.Controls.Add(this.tlpKartlar);
        this.Controls.Add(this.txtAra);
        this.Controls.Add(this.cmbKategori);
        this.Controls.Add(this.cmbDurum);
        this.Controls.Add(this.chkSuresiDolanlar);
        this.Controls.Add(this.btnTemizle);
        this.Controls.Add(this.dgvEsyalar);
        this.Controls.Add(this.pnlDetay);
        this.Name = "EsyalarSayfasi";
        this.Size = new System.Drawing.Size(970, 708);
        ((System.ComponentModel.ISupportInitialize)(this.dgvEsyalar)).EndInit();
        this.pnlDetay.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Label lblSayi;
    private System.Windows.Forms.Button btnYeniEsya;
    private System.Windows.Forms.TableLayoutPanel tlpKartlar;
    private System.Windows.Forms.TextBox txtAra;
    private System.Windows.Forms.ComboBox cmbKategori;
    private System.Windows.Forms.ComboBox cmbDurum;
    private System.Windows.Forms.CheckBox chkSuresiDolanlar;
    private System.Windows.Forms.Button btnTemizle;
    private System.Windows.Forms.DataGridView dgvEsyalar;
    private System.Windows.Forms.Panel pnlDetay;
    private System.Windows.Forms.Label lblDetayBaslik;
    private System.Windows.Forms.Label lblDetay;
    private System.Windows.Forms.Label lblIlanBilgi;
    private System.Windows.Forms.Button btnTeslimEt;
    private System.Windows.Forms.Button btnDuzenle;
    private System.Windows.Forms.Button btnEldenCikar;
}
