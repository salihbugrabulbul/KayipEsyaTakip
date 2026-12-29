#nullable disable

namespace KayipEsya.UI;

partial class IstatistikSayfasi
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
        this.btnYenile = new System.Windows.Forms.Button();
        this.tlpKartlar = new System.Windows.Forms.TableLayoutPanel();
        this.lblOzet = new System.Windows.Forms.Label();
        this.pnlKategori = new System.Windows.Forms.Panel();
        this.lblKategoriBaslik = new System.Windows.Forms.Label();
        this.dgvKategoriler = new System.Windows.Forms.DataGridView();
        this.pnlYer = new System.Windows.Forms.Panel();
        this.lblYerBaslik = new System.Windows.Forms.Label();
        this.dgvYerler = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvYerler)).BeginInit();
        this.pnlKategori.SuspendLayout();
        this.pnlYer.SuspendLayout();
        this.SuspendLayout();
        //
        // lblBaslik
        //
        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Location = new System.Drawing.Point(0, 0);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Tag = "baslik";
        this.lblBaslik.Text = "İstatistikler";
        //
        // btnYenile
        //
        this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnYenile.Location = new System.Drawing.Point(860, 0);
        this.btnYenile.Name = "btnYenile";
        this.btnYenile.Size = new System.Drawing.Size(110, 38);
        this.btnYenile.TabIndex = 0;
        this.btnYenile.Text = "Yenile";
        this.btnYenile.Click += new System.EventHandler(this.BtnYenile_Click);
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
        // lblOzet
        //
        this.lblOzet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblOzet.Location = new System.Drawing.Point(0, 142);
        this.lblOzet.Name = "lblOzet";
        this.lblOzet.Size = new System.Drawing.Size(970, 40);
        this.lblOzet.Tag = "soluk";
        this.lblOzet.Text = "";
        //
        // pnlKategori
        //
        this.pnlKategori.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlKategori.Controls.Add(this.lblKategoriBaslik);
        this.pnlKategori.Controls.Add(this.dgvKategoriler);
        this.pnlKategori.Location = new System.Drawing.Point(0, 190);
        this.pnlKategori.Name = "pnlKategori";
        this.pnlKategori.Size = new System.Drawing.Size(970, 236);
        this.pnlKategori.TabIndex = 2;
        this.pnlKategori.Tag = "kart";
        //
        // lblKategoriBaslik
        //
        this.lblKategoriBaslik.AutoSize = true;
        this.lblKategoriBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblKategoriBaslik.Location = new System.Drawing.Point(16, 14);
        this.lblKategoriBaslik.Name = "lblKategoriBaslik";
        this.lblKategoriBaslik.Text = "Kategorilere göre";
        //
        // dgvKategoriler
        //
        this.dgvKategoriler.AllowUserToAddRows = false;
        this.dgvKategoriler.AllowUserToDeleteRows = false;
        this.dgvKategoriler.AllowUserToResizeRows = false;
        this.dgvKategoriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvKategoriler.AutoGenerateColumns = false;
        this.dgvKategoriler.Location = new System.Drawing.Point(16, 44);
        this.dgvKategoriler.Name = "dgvKategoriler";
        this.dgvKategoriler.ReadOnly = true;
        this.dgvKategoriler.Size = new System.Drawing.Size(938, 178);
        this.dgvKategoriler.TabIndex = 0;
        //
        // pnlYer
        //
        this.pnlYer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlYer.Controls.Add(this.lblYerBaslik);
        this.pnlYer.Controls.Add(this.dgvYerler);
        this.pnlYer.Location = new System.Drawing.Point(0, 438);
        this.pnlYer.Name = "pnlYer";
        this.pnlYer.Size = new System.Drawing.Size(970, 270);
        this.pnlYer.TabIndex = 3;
        this.pnlYer.Tag = "kart";
        //
        // lblYerBaslik
        //
        this.lblYerBaslik.AutoSize = true;
        this.lblYerBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblYerBaslik.Location = new System.Drawing.Point(16, 14);
        this.lblYerBaslik.Name = "lblYerBaslik";
        this.lblYerBaslik.Text = "En çok eşya bulunan yerler";
        //
        // dgvYerler
        //
        this.dgvYerler.AllowUserToAddRows = false;
        this.dgvYerler.AllowUserToDeleteRows = false;
        this.dgvYerler.AllowUserToResizeRows = false;
        this.dgvYerler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvYerler.AutoGenerateColumns = false;
        this.dgvYerler.Location = new System.Drawing.Point(16, 44);
        this.dgvYerler.Name = "dgvYerler";
        this.dgvYerler.ReadOnly = true;
        this.dgvYerler.Size = new System.Drawing.Size(938, 212);
        this.dgvYerler.TabIndex = 0;
        //
        // IstatistikSayfasi
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.lblBaslik);
        this.Controls.Add(this.btnYenile);
        this.Controls.Add(this.tlpKartlar);
        this.Controls.Add(this.lblOzet);
        this.Controls.Add(this.pnlKategori);
        this.Controls.Add(this.pnlYer);
        this.Name = "IstatistikSayfasi";
        this.Size = new System.Drawing.Size(970, 708);
        ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvYerler)).EndInit();
        this.pnlKategori.ResumeLayout(false);
        this.pnlKategori.PerformLayout();
        this.pnlYer.ResumeLayout(false);
        this.pnlYer.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Button btnYenile;
    private System.Windows.Forms.TableLayoutPanel tlpKartlar;
    private System.Windows.Forms.Label lblOzet;
    private System.Windows.Forms.Panel pnlKategori;
    private System.Windows.Forms.Label lblKategoriBaslik;
    private System.Windows.Forms.DataGridView dgvKategoriler;
    private System.Windows.Forms.Panel pnlYer;
    private System.Windows.Forms.Label lblYerBaslik;
    private System.Windows.Forms.DataGridView dgvYerler;
}
