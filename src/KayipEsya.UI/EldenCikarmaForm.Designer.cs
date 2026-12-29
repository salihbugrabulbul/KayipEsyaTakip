#nullable disable

namespace KayipEsya.UI;

partial class EldenCikarmaForm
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
        this.lblSure = new System.Windows.Forms.Label();
        this.lblTur = new System.Windows.Forms.Label();
        this.cmbTur = new System.Windows.Forms.ComboBox();
        this.lblAciklama = new System.Windows.Forms.Label();
        this.txtAciklama = new System.Windows.Forms.TextBox();
        this.btnEldenCikar = new System.Windows.Forms.Button();
        this.btnIptal = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblEsya
        //
        this.lblEsya.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblEsya.Location = new System.Drawing.Point(15, 12);
        this.lblEsya.Name = "lblEsya";
        this.lblEsya.Size = new System.Drawing.Size(420, 42);
        this.lblEsya.Text = "";
        //
        // lblSure
        //
        this.lblSure.BackColor = System.Drawing.Color.LightYellow;
        this.lblSure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblSure.Location = new System.Drawing.Point(15, 58);
        this.lblSure.Name = "lblSure";
        this.lblSure.Padding = new System.Windows.Forms.Padding(4);
        this.lblSure.Size = new System.Drawing.Size(420, 48);
        this.lblSure.Text = "";
        //
        // lblTur
        //
        this.lblTur.AutoSize = true;
        this.lblTur.Location = new System.Drawing.Point(15, 122);
        this.lblTur.Name = "lblTur";
        this.lblTur.Text = "Yapılan işlem *";
        //
        // cmbTur
        //
        this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTur.Location = new System.Drawing.Point(135, 119);
        this.cmbTur.Name = "cmbTur";
        this.cmbTur.Size = new System.Drawing.Size(300, 23);
        this.cmbTur.TabIndex = 0;
        //
        // lblAciklama
        //
        this.lblAciklama.AutoSize = true;
        this.lblAciklama.Location = new System.Drawing.Point(15, 154);
        this.lblAciklama.Name = "lblAciklama";
        this.lblAciklama.Text = "Açıklama *";
        //
        // txtAciklama
        //
        this.txtAciklama.Location = new System.Drawing.Point(135, 151);
        this.txtAciklama.MaxLength = 200;
        this.txtAciklama.Multiline = true;
        this.txtAciklama.Name = "txtAciklama";
        this.txtAciklama.PlaceholderText = "Kime bağışlandı, nasıl imha edildi, hangi kuruma verildi...";
        this.txtAciklama.Size = new System.Drawing.Size(300, 70);
        this.txtAciklama.TabIndex = 1;
        //
        // btnEldenCikar
        //
        this.btnEldenCikar.Location = new System.Drawing.Point(225, 236);
        this.btnEldenCikar.Name = "btnEldenCikar";
        this.btnEldenCikar.Size = new System.Drawing.Size(110, 32);
        this.btnEldenCikar.TabIndex = 2;
        this.btnEldenCikar.Tag = "tehlike";
        this.btnEldenCikar.Text = "Elden Çıkar";
        this.btnEldenCikar.UseVisualStyleBackColor = true;
        this.btnEldenCikar.Click += new System.EventHandler(this.BtnEldenCikar_Click);
        //
        // btnIptal
        //
        this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnIptal.Location = new System.Drawing.Point(340, 236);
        this.btnIptal.Name = "btnIptal";
        this.btnIptal.Size = new System.Drawing.Size(95, 32);
        this.btnIptal.TabIndex = 3;
        this.btnIptal.Text = "İptal";
        this.btnIptal.UseVisualStyleBackColor = true;
        //
        // EldenCikarmaForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnIptal;
        this.ClientSize = new System.Drawing.Size(452, 282);
        this.Controls.Add(this.lblEsya);
        this.Controls.Add(this.lblSure);
        this.Controls.Add(this.lblTur);
        this.Controls.Add(this.cmbTur);
        this.Controls.Add(this.lblAciklama);
        this.Controls.Add(this.txtAciklama);
        this.Controls.Add(this.btnEldenCikar);
        this.Controls.Add(this.btnIptal);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "EldenCikarmaForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Eşyayı Elden Çıkar";
        this.Load += new System.EventHandler(this.EldenCikarmaForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblEsya;
    private System.Windows.Forms.Label lblSure;
    private System.Windows.Forms.Label lblTur;
    private System.Windows.Forms.ComboBox cmbTur;
    private System.Windows.Forms.Label lblAciklama;
    private System.Windows.Forms.TextBox txtAciklama;
    private System.Windows.Forms.Button btnEldenCikar;
    private System.Windows.Forms.Button btnIptal;
}
