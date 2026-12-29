#nullable disable

namespace KayipEsya.UI;

partial class GorevlilerSayfasi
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
        this.lblAciklama = new System.Windows.Forms.Label();
        this.btnYeniGorevli = new System.Windows.Forms.Button();
        this.dgvGorevliler = new System.Windows.Forms.DataGridView();
        this.btnAktiflik = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvGorevliler)).BeginInit();
        this.SuspendLayout();
        //
        // lblBaslik
        //
        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Location = new System.Drawing.Point(0, 0);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Tag = "baslik";
        this.lblBaslik.Text = "Görevliler";
        //
        // lblAciklama
        //
        this.lblAciklama.AutoSize = true;
        this.lblAciklama.Location = new System.Drawing.Point(2, 44);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Tag = "soluk";
        this.lblAciklama.Text = "Pasife alınan görevli giriş yapamaz. Geçmiş kayıtlarında adı görünmeye devam eder.";
        //
        // btnYeniGorevli
        //
        this.btnYeniGorevli.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnYeniGorevli.Location = new System.Drawing.Point(820, 0);
        this.btnYeniGorevli.Name = "btnYeniGorevli";
        this.btnYeniGorevli.Size = new System.Drawing.Size(150, 38);
        this.btnYeniGorevli.TabIndex = 0;
        this.btnYeniGorevli.Tag = "birincil";
        this.btnYeniGorevli.Text = "+  Yeni görevli";
        this.btnYeniGorevli.Click += new System.EventHandler(this.BtnYeniGorevli_Click);
        //
        // dgvGorevliler
        //
        this.dgvGorevliler.AllowUserToAddRows = false;
        this.dgvGorevliler.AllowUserToDeleteRows = false;
        this.dgvGorevliler.AllowUserToResizeRows = false;
        this.dgvGorevliler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvGorevliler.AutoGenerateColumns = false;
        this.dgvGorevliler.Location = new System.Drawing.Point(0, 76);
        this.dgvGorevliler.MultiSelect = false;
        this.dgvGorevliler.Name = "dgvGorevliler";
        this.dgvGorevliler.ReadOnly = true;
        this.dgvGorevliler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvGorevliler.Size = new System.Drawing.Size(970, 572);
        this.dgvGorevliler.TabIndex = 1;
        this.dgvGorevliler.SelectionChanged += new System.EventHandler(this.DgvGorevliler_SelectionChanged);
        //
        // btnAktiflik
        //
        this.btnAktiflik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnAktiflik.Location = new System.Drawing.Point(0, 662);
        this.btnAktiflik.Name = "btnAktiflik";
        this.btnAktiflik.Size = new System.Drawing.Size(200, 38);
        this.btnAktiflik.TabIndex = 2;
        this.btnAktiflik.Text = "Pasife al";
        this.btnAktiflik.Click += new System.EventHandler(this.BtnAktiflik_Click);
        //
        // GorevlilerSayfasi
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.lblBaslik);
        this.Controls.Add(this.lblAciklama);
        this.Controls.Add(this.btnYeniGorevli);
        this.Controls.Add(this.dgvGorevliler);
        this.Controls.Add(this.btnAktiflik);
        this.Name = "GorevlilerSayfasi";
        this.Size = new System.Drawing.Size(970, 708);
        ((System.ComponentModel.ISupportInitialize)(this.dgvGorevliler)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Label lblAciklama;
    private System.Windows.Forms.Button btnYeniGorevli;
    private System.Windows.Forms.DataGridView dgvGorevliler;
    private System.Windows.Forms.Button btnAktiflik;
}
