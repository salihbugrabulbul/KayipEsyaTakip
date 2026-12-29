#nullable disable

namespace KayipEsya.UI;

partial class TeslimForm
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
        this.lblEsya = new System.Windows.Forms.Label();
        this.lblSart = new System.Windows.Forms.Label();
        this.lblAdSoyad = new System.Windows.Forms.Label();
        this.txtAdSoyad = new System.Windows.Forms.TextBox();
        this.lblKimlikNo = new System.Windows.Forms.Label();
        this.txtKimlikNo = new System.Windows.Forms.TextBox();
        this.lblTelefon = new System.Windows.Forms.Label();
        this.txtTelefon = new System.Windows.Forms.TextBox();
        this.lblTarif = new System.Windows.Forms.Label();
        this.txtTarif = new System.Windows.Forms.TextBox();
        this.lblSeriNo = new System.Windows.Forms.Label();
        this.txtSeriNo = new System.Windows.Forms.TextBox();
        this.btnTeslimEt = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblEsya
        //
        this.lblEsya.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblEsya.Location = new System.Drawing.Point(15, 12);
        this.lblEsya.Name = "lblEsya";
        this.lblEsya.Size = new System.Drawing.Size(440, 42);
        this.lblEsya.Text = "";
        //
        // lblSart
        //
        this.lblSart.BackColor = System.Drawing.Color.LightYellow;
        this.lblSart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblSart.Location = new System.Drawing.Point(15, 58);
        this.lblSart.Name = "lblSart";
        this.lblSart.Padding = new System.Windows.Forms.Padding(4);
        this.lblSart.Size = new System.Drawing.Size(440, 48);
        this.lblSart.Text = "";
        //
        // lblAdSoyad
        //
        this.lblAdSoyad.AutoSize = true;
        this.lblAdSoyad.Location = new System.Drawing.Point(15, 122);
        this.lblAdSoyad.Name = "lblAdSoyad";
        this.lblAdSoyad.Text = "Ad soyad *";
        //
        // txtAdSoyad
        //
        this.txtAdSoyad.Location = new System.Drawing.Point(155, 119);
        this.txtAdSoyad.MaxLength = 100;
        this.txtAdSoyad.Name = "txtAdSoyad";
        this.txtAdSoyad.Size = new System.Drawing.Size(300, 23);
        this.txtAdSoyad.TabIndex = 0;
        //
        // lblKimlikNo
        //
        this.lblKimlikNo.AutoSize = true;
        this.lblKimlikNo.Location = new System.Drawing.Point(15, 154);
        this.lblKimlikNo.Name = "lblKimlikNo";
        this.lblKimlikNo.Text = "T.C. kimlik no *";
        //
        // txtKimlikNo
        //
        this.txtKimlikNo.Location = new System.Drawing.Point(155, 151);
        this.txtKimlikNo.MaxLength = 11;
        this.txtKimlikNo.Name = "txtKimlikNo";
        this.txtKimlikNo.Size = new System.Drawing.Size(150, 23);
        this.txtKimlikNo.TabIndex = 1;
        //
        // lblTelefon
        //
        this.lblTelefon.AutoSize = true;
        this.lblTelefon.Location = new System.Drawing.Point(15, 186);
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Text = "Telefon *";
        //
        // txtTelefon
        //
        this.txtTelefon.Location = new System.Drawing.Point(155, 183);
        this.txtTelefon.MaxLength = 20;
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.Size = new System.Drawing.Size(150, 23);
        this.txtTelefon.TabIndex = 2;
        //
        // lblTarif
        //
        this.lblTarif.AutoSize = true;
        this.lblTarif.Location = new System.Drawing.Point(15, 218);
        this.lblTarif.Name = "lblTarif";
        this.lblTarif.Text = "Eşyanın tarifi";
        //
        // txtTarif
        //
        this.txtTarif.Location = new System.Drawing.Point(155, 215);
        this.txtTarif.Multiline = true;
        this.txtTarif.Name = "txtTarif";
        this.txtTarif.Size = new System.Drawing.Size(300, 60);
        this.txtTarif.TabIndex = 3;
        //
        // lblSeriNo
        //
        this.lblSeriNo.AutoSize = true;
        this.lblSeriNo.Location = new System.Drawing.Point(15, 287);
        this.lblSeriNo.Name = "lblSeriNo";
        this.lblSeriNo.Text = "Söylenen seri no";
        //
        // txtSeriNo
        //
        this.txtSeriNo.Location = new System.Drawing.Point(155, 284);
        this.txtSeriNo.MaxLength = 50;
        this.txtSeriNo.Name = "txtSeriNo";
        this.txtSeriNo.Size = new System.Drawing.Size(300, 23);
        this.txtSeriNo.TabIndex = 4;
        //
        // btnTeslimEt
        //
        this.btnTeslimEt.Location = new System.Drawing.Point(245, 325);
        this.btnTeslimEt.Name = "btnTeslimEt";
        this.btnTeslimEt.Size = new System.Drawing.Size(105, 32);
        this.btnTeslimEt.TabIndex = 5;
        this.btnTeslimEt.Tag = "basari";
        this.btnTeslimEt.Text = "Teslim Et";
        this.btnTeslimEt.UseVisualStyleBackColor = true;
        this.btnTeslimEt.Click += new System.EventHandler(this.btnTeslimEt_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(360, 325);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(95, 32);
        this.btnIptal.TabIndex = 6;
        this.btnIptal.Text = "Kapat";
        this.btnIptal.UseVisualStyleBackColor = true;
        //
        // TeslimForm
        //
        this.AcceptButton = this.btnTeslimEt;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(472, 372);
        this.Controls.Add(this.lblEsya);
        this.Controls.Add(this.lblSart);
        this.Controls.Add(this.lblAdSoyad);
        this.Controls.Add(this.txtAdSoyad);
        this.Controls.Add(this.lblKimlikNo);
        this.Controls.Add(this.txtKimlikNo);
        this.Controls.Add(this.lblTelefon);
        this.Controls.Add(this.txtTelefon);
        this.Controls.Add(this.lblTarif);
        this.Controls.Add(this.txtTarif);
        this.Controls.Add(this.lblSeriNo);
        this.Controls.Add(this.txtSeriNo);
        this.Controls.Add(this.btnTeslimEt);
        this.Controls.Add(this.btnIptal);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "TeslimForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Eşyayı Sahibine Teslim Et";
        this.Load += new System.EventHandler(this.TeslimForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblEsya;
    private System.Windows.Forms.Label lblSart;
    private System.Windows.Forms.Label lblAdSoyad;
    private System.Windows.Forms.TextBox txtAdSoyad;
    private System.Windows.Forms.Label lblKimlikNo;
    private System.Windows.Forms.TextBox txtKimlikNo;
    private System.Windows.Forms.Label lblTelefon;
    private System.Windows.Forms.TextBox txtTelefon;
    private System.Windows.Forms.Label lblTarif;
    private System.Windows.Forms.TextBox txtTarif;
    private System.Windows.Forms.Label lblSeriNo;
    private System.Windows.Forms.TextBox txtSeriNo;
    private System.Windows.Forms.Button btnTeslimEt;
    private System.Windows.Forms.Button btnIptal;
}
