#nullable disable

namespace KayipEsya.UI;

partial class ParolaForm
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
        this.lblEski = new System.Windows.Forms.Label();
        this.txtEski = new System.Windows.Forms.TextBox();
        this.lblYeni = new System.Windows.Forms.Label();
        this.txtYeni = new System.Windows.Forms.TextBox();
        this.lblYeniTekrar = new System.Windows.Forms.Label();
        this.txtYeniTekrar = new System.Windows.Forms.TextBox();
        this.lblIpucu = new System.Windows.Forms.Label();
        this.btnKaydet = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblEski
        //
        this.lblEski.AutoSize = true;
        this.lblEski.Location = new System.Drawing.Point(18, 22);
        this.lblEski.Name = "lblEski";
        this.lblEski.Text = "Mevcut parola";
        //
        // txtEski
        //
        this.txtEski.Location = new System.Drawing.Point(140, 19);
        this.txtEski.Name = "txtEski";
        this.txtEski.Size = new System.Drawing.Size(240, 23);
        this.txtEski.TabIndex = 0;
        this.txtEski.UseSystemPasswordChar = true;
        //
        // lblYeni
        //
        this.lblYeni.AutoSize = true;
        this.lblYeni.Location = new System.Drawing.Point(18, 56);
        this.lblYeni.Name = "lblYeni";
        this.lblYeni.Text = "Yeni parola";
        //
        // txtYeni
        //
        this.txtYeni.Location = new System.Drawing.Point(140, 53);
        this.txtYeni.Name = "txtYeni";
        this.txtYeni.Size = new System.Drawing.Size(240, 23);
        this.txtYeni.TabIndex = 1;
        this.txtYeni.UseSystemPasswordChar = true;
        //
        // lblYeniTekrar
        //
        this.lblYeniTekrar.AutoSize = true;
        this.lblYeniTekrar.Location = new System.Drawing.Point(18, 90);
        this.lblYeniTekrar.Name = "lblYeniTekrar";
        this.lblYeniTekrar.Text = "Yeni parola (tekrar)";
        //
        // txtYeniTekrar
        //
        this.txtYeniTekrar.Location = new System.Drawing.Point(140, 87);
        this.txtYeniTekrar.Name = "txtYeniTekrar";
        this.txtYeniTekrar.Size = new System.Drawing.Size(240, 23);
        this.txtYeniTekrar.TabIndex = 2;
        this.txtYeniTekrar.UseSystemPasswordChar = true;
        //
        // lblIpucu
        //
        this.lblIpucu.Location = new System.Drawing.Point(18, 120);
        this.lblIpucu.Name = "lblIpucu";
        this.lblIpucu.Size = new System.Drawing.Size(362, 22);
        this.lblIpucu.Tag = "soluk";
        this.lblIpucu.Text = "En az 8 karakter, en az bir harf ve bir rakam.";
        //
        // btnKaydet
        //
        this.btnKaydet.Location = new System.Drawing.Point(176, 152);
        this.btnKaydet.Name = "btnKaydet";
        this.btnKaydet.Size = new System.Drawing.Size(100, 36);
        this.btnKaydet.TabIndex = 3;
        this.btnKaydet.Tag = "birincil";
        this.btnKaydet.Text = "Değiştir";
        this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(282, 152);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(98, 36);
        this.btnIptal.TabIndex = 4;
        this.btnIptal.Text = "İptal";
        //
        // ParolaForm
        //
        this.AcceptButton = this.btnKaydet;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(400, 204);
        this.Controls.Add(this.lblEski);
        this.Controls.Add(this.txtEski);
        this.Controls.Add(this.lblYeni);
        this.Controls.Add(this.txtYeni);
        this.Controls.Add(this.lblYeniTekrar);
        this.Controls.Add(this.txtYeniTekrar);
        this.Controls.Add(this.lblIpucu);
        this.Controls.Add(this.btnKaydet);
        this.Controls.Add(this.btnIptal);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ParolaForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Parolamı değiştir";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblEski;
    private System.Windows.Forms.TextBox txtEski;
    private System.Windows.Forms.Label lblYeni;
    private System.Windows.Forms.TextBox txtYeni;
    private System.Windows.Forms.Label lblYeniTekrar;
    private System.Windows.Forms.TextBox txtYeniTekrar;
    private System.Windows.Forms.Label lblIpucu;
    private System.Windows.Forms.Button btnKaydet;
    private System.Windows.Forms.Button btnIptal;
}
