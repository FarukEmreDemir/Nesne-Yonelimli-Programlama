namespace TeknikServisTakip.Forms
{
    partial class FrmIsEmri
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpKisiler = new System.Windows.Forms.GroupBox();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblPersonel = new System.Windows.Forms.Label();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.grpCihaz = new System.Windows.Forms.GroupBox();
            this.rdoYeniCihaz = new System.Windows.Forms.RadioButton();
            this.rdoKayitliCihaz = new System.Windows.Forms.RadioButton();
            this.cmbKayitliCihaz = new System.Windows.Forms.ComboBox();
            this.lblCihazTuru = new System.Windows.Forms.Label();
            this.cmbCihazTuru = new System.Windows.Forms.ComboBox();
            this.lblSeriNo = new System.Windows.Forms.Label();
            this.txtSeriNo = new System.Windows.Forms.TextBox();
            this.lblMarka = new System.Windows.Forms.Label();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblRam = new System.Windows.Forms.Label();
            this.txtRam = new System.Windows.Forms.TextBox();
            this.lblIslemci = new System.Windows.Forms.Label();
            this.txtIslemci = new System.Windows.Forms.TextBox();
            this.lblIsletimSistemi = new System.Windows.Forms.Label();
            this.txtIsletimSistemi = new System.Windows.Forms.TextBox();
            this.grpIsEmri = new System.Windows.Forms.GroupBox();
            this.lblArizaAciklamasi = new System.Windows.Forms.Label();
            this.txtArizaAciklamasi = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblUcret = new System.Windows.Forms.Label();
            this.txtUcret = new System.Windows.Forms.TextBox();
            this.lblTeslimTarihi = new System.Windows.Forms.Label();
            this.dtpTeslimTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblYapilanIslem = new System.Windows.Forms.Label();
            this.txtYapilanIslem = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.grpKisiler.SuspendLayout();
            this.grpCihaz.SuspendLayout();
            this.grpIsEmri.SuspendLayout();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Text = "Cihaz / İş Emri Oluşturma";
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(860, 52);
            this.lblBaslik.TabIndex = 0;
            //
            // grpKisiler
            //
            this.grpKisiler.Controls.Add(this.lblMusteri);
            this.grpKisiler.Controls.Add(this.cmbMusteri);
            this.grpKisiler.Controls.Add(this.lblPersonel);
            this.grpKisiler.Controls.Add(this.cmbPersonel);
            this.grpKisiler.Text = "Müşteri ve Personel";
            this.grpKisiler.Location = new System.Drawing.Point(20, 66);
            this.grpKisiler.Name = "grpKisiler";
            this.grpKisiler.Size = new System.Drawing.Size(400, 140);
            this.grpKisiler.TabIndex = 1;
            //
            // lblMusteri
            //
            this.lblMusteri.Text = "Müşteri *";
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Location = new System.Drawing.Point(16, 24);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.TabIndex = 0;
            //
            // cmbMusteri
            //
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.Location = new System.Drawing.Point(16, 44);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(368, 23);
            this.cmbMusteri.TabIndex = 1;
            this.cmbMusteri.SelectedIndexChanged += new System.EventHandler(this.cmbMusteri_SelectedIndexChanged);
            //
            // lblPersonel
            //
            this.lblPersonel.Text = "Sorumlu Personel *";
            this.lblPersonel.AutoSize = true;
            this.lblPersonel.Location = new System.Drawing.Point(16, 78);
            this.lblPersonel.Name = "lblPersonel";
            this.lblPersonel.TabIndex = 2;
            //
            // cmbPersonel
            //
            this.cmbPersonel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPersonel.Location = new System.Drawing.Point(16, 98);
            this.cmbPersonel.Name = "cmbPersonel";
            this.cmbPersonel.Size = new System.Drawing.Size(368, 23);
            this.cmbPersonel.TabIndex = 3;
            //
            // grpCihaz
            //
            this.grpCihaz.Controls.Add(this.rdoYeniCihaz);
            this.grpCihaz.Controls.Add(this.rdoKayitliCihaz);
            this.grpCihaz.Controls.Add(this.cmbKayitliCihaz);
            this.grpCihaz.Controls.Add(this.lblCihazTuru);
            this.grpCihaz.Controls.Add(this.cmbCihazTuru);
            this.grpCihaz.Controls.Add(this.lblSeriNo);
            this.grpCihaz.Controls.Add(this.txtSeriNo);
            this.grpCihaz.Controls.Add(this.lblMarka);
            this.grpCihaz.Controls.Add(this.txtMarka);
            this.grpCihaz.Controls.Add(this.lblModel);
            this.grpCihaz.Controls.Add(this.txtModel);
            this.grpCihaz.Controls.Add(this.lblRam);
            this.grpCihaz.Controls.Add(this.txtRam);
            this.grpCihaz.Controls.Add(this.lblIslemci);
            this.grpCihaz.Controls.Add(this.txtIslemci);
            this.grpCihaz.Controls.Add(this.lblIsletimSistemi);
            this.grpCihaz.Controls.Add(this.txtIsletimSistemi);
            this.grpCihaz.Text = "Cihaz";
            this.grpCihaz.Location = new System.Drawing.Point(20, 216);
            this.grpCihaz.Name = "grpCihaz";
            this.grpCihaz.Size = new System.Drawing.Size(400, 324);
            this.grpCihaz.TabIndex = 2;
            //
            // rdoYeniCihaz
            //
            this.rdoYeniCihaz.Text = "Yeni cihaz";
            this.rdoYeniCihaz.AutoSize = true;
            this.rdoYeniCihaz.Checked = true;
            this.rdoYeniCihaz.TabStop = true;
            this.rdoYeniCihaz.Location = new System.Drawing.Point(16, 26);
            this.rdoYeniCihaz.Name = "rdoYeniCihaz";
            this.rdoYeniCihaz.TabIndex = 0;
            this.rdoYeniCihaz.CheckedChanged += new System.EventHandler(this.rdoYeniCihaz_CheckedChanged);
            //
            // rdoKayitliCihaz
            //
            this.rdoKayitliCihaz.Text = "Müşterinin kayıtlı cihazı";
            this.rdoKayitliCihaz.AutoSize = true;
            this.rdoKayitliCihaz.Location = new System.Drawing.Point(120, 26);
            this.rdoKayitliCihaz.Name = "rdoKayitliCihaz";
            this.rdoKayitliCihaz.TabIndex = 1;
            //
            // cmbKayitliCihaz
            //
            this.cmbKayitliCihaz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKayitliCihaz.Location = new System.Drawing.Point(16, 54);
            this.cmbKayitliCihaz.Name = "cmbKayitliCihaz";
            this.cmbKayitliCihaz.Size = new System.Drawing.Size(368, 23);
            this.cmbKayitliCihaz.TabIndex = 2;
            //
            // lblCihazTuru
            //
            this.lblCihazTuru.Text = "Cihaz Türü *";
            this.lblCihazTuru.AutoSize = true;
            this.lblCihazTuru.Location = new System.Drawing.Point(16, 90);
            this.lblCihazTuru.Name = "lblCihazTuru";
            this.lblCihazTuru.TabIndex = 3;
            //
            // cmbCihazTuru
            //
            this.cmbCihazTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCihazTuru.Location = new System.Drawing.Point(16, 110);
            this.cmbCihazTuru.Name = "cmbCihazTuru";
            this.cmbCihazTuru.Size = new System.Drawing.Size(176, 23);
            this.cmbCihazTuru.TabIndex = 4;
            this.cmbCihazTuru.SelectedIndexChanged += new System.EventHandler(this.cmbCihazTuru_SelectedIndexChanged);
            //
            // lblSeriNo
            //
            this.lblSeriNo.Text = "Seri No * (5-20 karakter)";
            this.lblSeriNo.AutoSize = true;
            this.lblSeriNo.Location = new System.Drawing.Point(208, 90);
            this.lblSeriNo.Name = "lblSeriNo";
            this.lblSeriNo.TabIndex = 5;
            //
            // txtSeriNo
            //
            this.txtSeriNo.Location = new System.Drawing.Point(208, 110);
            this.txtSeriNo.Name = "txtSeriNo";
            this.txtSeriNo.Size = new System.Drawing.Size(176, 23);
            this.txtSeriNo.TabIndex = 6;
            //
            // lblMarka
            //
            this.lblMarka.Text = "Marka *";
            this.lblMarka.AutoSize = true;
            this.lblMarka.Location = new System.Drawing.Point(16, 146);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.TabIndex = 7;
            //
            // txtMarka
            //
            this.txtMarka.Location = new System.Drawing.Point(16, 166);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(176, 23);
            this.txtMarka.TabIndex = 8;
            //
            // lblModel
            //
            this.lblModel.Text = "Model *";
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(208, 146);
            this.lblModel.Name = "lblModel";
            this.lblModel.TabIndex = 9;
            //
            // txtModel
            //
            this.txtModel.Location = new System.Drawing.Point(208, 166);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(176, 23);
            this.txtModel.TabIndex = 10;
            //
            // lblRam
            //
            this.lblRam.Text = "RAM (GB) * - Bilgisayar";
            this.lblRam.AutoSize = true;
            this.lblRam.Location = new System.Drawing.Point(16, 202);
            this.lblRam.Name = "lblRam";
            this.lblRam.TabIndex = 11;
            //
            // txtRam
            //
            this.txtRam.Location = new System.Drawing.Point(16, 222);
            this.txtRam.Name = "txtRam";
            this.txtRam.Size = new System.Drawing.Size(176, 23);
            this.txtRam.TabIndex = 12;
            //
            // lblIslemci
            //
            this.lblIslemci.Text = "İşlemci - Bilgisayar";
            this.lblIslemci.AutoSize = true;
            this.lblIslemci.Location = new System.Drawing.Point(208, 202);
            this.lblIslemci.Name = "lblIslemci";
            this.lblIslemci.TabIndex = 13;
            //
            // txtIslemci
            //
            this.txtIslemci.Location = new System.Drawing.Point(208, 222);
            this.txtIslemci.Name = "txtIslemci";
            this.txtIslemci.Size = new System.Drawing.Size(176, 23);
            this.txtIslemci.TabIndex = 14;
            //
            // lblIsletimSistemi
            //
            this.lblIsletimSistemi.Text = "İşletim Sistemi * - Telefon";
            this.lblIsletimSistemi.AutoSize = true;
            this.lblIsletimSistemi.Location = new System.Drawing.Point(16, 258);
            this.lblIsletimSistemi.Name = "lblIsletimSistemi";
            this.lblIsletimSistemi.TabIndex = 15;
            //
            // txtIsletimSistemi
            //
            this.txtIsletimSistemi.Location = new System.Drawing.Point(16, 278);
            this.txtIsletimSistemi.Name = "txtIsletimSistemi";
            this.txtIsletimSistemi.Size = new System.Drawing.Size(176, 23);
            this.txtIsletimSistemi.TabIndex = 16;
            //
            // grpIsEmri
            //
            this.grpIsEmri.Controls.Add(this.lblArizaAciklamasi);
            this.grpIsEmri.Controls.Add(this.txtArizaAciklamasi);
            this.grpIsEmri.Controls.Add(this.lblDurum);
            this.grpIsEmri.Controls.Add(this.cmbDurum);
            this.grpIsEmri.Controls.Add(this.lblUcret);
            this.grpIsEmri.Controls.Add(this.txtUcret);
            this.grpIsEmri.Controls.Add(this.lblTeslimTarihi);
            this.grpIsEmri.Controls.Add(this.dtpTeslimTarihi);
            this.grpIsEmri.Controls.Add(this.lblYapilanIslem);
            this.grpIsEmri.Controls.Add(this.txtYapilanIslem);
            this.grpIsEmri.Text = "İş Emri";
            this.grpIsEmri.Location = new System.Drawing.Point(440, 66);
            this.grpIsEmri.Name = "grpIsEmri";
            this.grpIsEmri.Size = new System.Drawing.Size(400, 420);
            this.grpIsEmri.TabIndex = 3;
            //
            // lblArizaAciklamasi
            //
            this.lblArizaAciklamasi.Text = "Arıza Açıklaması * (en az 10 karakter)";
            this.lblArizaAciklamasi.AutoSize = true;
            this.lblArizaAciklamasi.Location = new System.Drawing.Point(16, 24);
            this.lblArizaAciklamasi.Name = "lblArizaAciklamasi";
            this.lblArizaAciklamasi.TabIndex = 0;
            //
            // txtArizaAciklamasi
            //
            this.txtArizaAciklamasi.Multiline = true;
            this.txtArizaAciklamasi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtArizaAciklamasi.Location = new System.Drawing.Point(16, 44);
            this.txtArizaAciklamasi.Name = "txtArizaAciklamasi";
            this.txtArizaAciklamasi.Size = new System.Drawing.Size(368, 100);
            this.txtArizaAciklamasi.TabIndex = 1;
            //
            // lblDurum
            //
            this.lblDurum.Text = "Durum *";
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(16, 158);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.TabIndex = 2;
            //
            // cmbDurum
            //
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(16, 178);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(176, 23);
            this.cmbDurum.TabIndex = 3;
            //
            // lblUcret
            //
            this.lblUcret.Text = "Tahmini Ücret (TL) *";
            this.lblUcret.AutoSize = true;
            this.lblUcret.Location = new System.Drawing.Point(208, 158);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.TabIndex = 4;
            //
            // txtUcret
            //
            this.txtUcret.Location = new System.Drawing.Point(208, 178);
            this.txtUcret.Name = "txtUcret";
            this.txtUcret.Size = new System.Drawing.Size(176, 23);
            this.txtUcret.TabIndex = 5;
            //
            // lblTeslimTarihi
            //
            this.lblTeslimTarihi.Text = "Teslim Tarihi *";
            this.lblTeslimTarihi.AutoSize = true;
            this.lblTeslimTarihi.Location = new System.Drawing.Point(16, 214);
            this.lblTeslimTarihi.Name = "lblTeslimTarihi";
            this.lblTeslimTarihi.TabIndex = 6;
            //
            // dtpTeslimTarihi
            //
            this.dtpTeslimTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTeslimTarihi.Location = new System.Drawing.Point(16, 234);
            this.dtpTeslimTarihi.Name = "dtpTeslimTarihi";
            this.dtpTeslimTarihi.Size = new System.Drawing.Size(176, 23);
            this.dtpTeslimTarihi.TabIndex = 7;
            //
            // lblYapilanIslem
            //
            this.lblYapilanIslem.Text = "Yapılan İşlem (Tamamlandı ise zorunlu)";
            this.lblYapilanIslem.AutoSize = true;
            this.lblYapilanIslem.Location = new System.Drawing.Point(16, 270);
            this.lblYapilanIslem.Name = "lblYapilanIslem";
            this.lblYapilanIslem.TabIndex = 8;
            //
            // txtYapilanIslem
            //
            this.txtYapilanIslem.Multiline = true;
            this.txtYapilanIslem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtYapilanIslem.Location = new System.Drawing.Point(16, 290);
            this.txtYapilanIslem.Name = "txtYapilanIslem";
            this.txtYapilanIslem.Size = new System.Drawing.Size(368, 100);
            this.txtYapilanIslem.TabIndex = 9;
            //
            // btnKaydet
            //
            this.btnKaydet.Text = "İş Emrini Kaydet";
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Location = new System.Drawing.Point(440, 502);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(240, 38);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Location = new System.Drawing.Point(690, 502);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(150, 38);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // FrmIsEmri
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(860, 560);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.grpKisiler);
            this.Controls.Add(this.grpCihaz);
            this.Controls.Add(this.grpIsEmri);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnTemizle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmIsEmri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cihaz / İş Emri Oluşturma";
            this.Load += new System.EventHandler(this.FrmIsEmri_Load);
            this.grpKisiler.ResumeLayout(false);
            this.grpKisiler.PerformLayout();
            this.grpCihaz.ResumeLayout(false);
            this.grpCihaz.PerformLayout();
            this.grpIsEmri.ResumeLayout(false);
            this.grpIsEmri.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpKisiler;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.GroupBox grpCihaz;
        private System.Windows.Forms.RadioButton rdoYeniCihaz;
        private System.Windows.Forms.RadioButton rdoKayitliCihaz;
        private System.Windows.Forms.ComboBox cmbKayitliCihaz;
        private System.Windows.Forms.Label lblCihazTuru;
        private System.Windows.Forms.ComboBox cmbCihazTuru;
        private System.Windows.Forms.Label lblSeriNo;
        private System.Windows.Forms.TextBox txtSeriNo;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblRam;
        private System.Windows.Forms.TextBox txtRam;
        private System.Windows.Forms.Label lblIslemci;
        private System.Windows.Forms.TextBox txtIslemci;
        private System.Windows.Forms.Label lblIsletimSistemi;
        private System.Windows.Forms.TextBox txtIsletimSistemi;
        private System.Windows.Forms.GroupBox grpIsEmri;
        private System.Windows.Forms.Label lblArizaAciklamasi;
        private System.Windows.Forms.TextBox txtArizaAciklamasi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.TextBox txtUcret;
        private System.Windows.Forms.Label lblTeslimTarihi;
        private System.Windows.Forms.DateTimePicker dtpTeslimTarihi;
        private System.Windows.Forms.Label lblYapilanIslem;
        private System.Windows.Forms.TextBox txtYapilanIslem;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnTemizle;
    }
}
