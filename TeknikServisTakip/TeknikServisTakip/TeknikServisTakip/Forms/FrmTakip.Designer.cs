namespace TeknikServisTakip.Forms
{
    partial class FrmTakip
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
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblBekliyor = new System.Windows.Forms.Label();
            this.lblInceleniyor = new System.Windows.Forms.Label();
            this.lblParcaBekliyor = new System.Windows.Forms.Label();
            this.lblTamamlandi = new System.Windows.Forms.Label();
            this.lblDurumFiltre = new System.Windows.Forms.Label();
            this.cmbDurumFiltre = new System.Windows.Forms.ComboBox();
            this.lblArama = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnCihazRaporu = new System.Windows.Forms.Button();
            this.dgvIsEmirleri = new System.Windows.Forms.DataGridView();
            this.grpGuncelle = new System.Windows.Forms.GroupBox();
            this.lblSecilen = new System.Windows.Forms.Label();
            this.lblYeniDurum = new System.Windows.Forms.Label();
            this.cmbYeniDurum = new System.Windows.Forms.ComboBox();
            this.lblYapilanIslem = new System.Windows.Forms.Label();
            this.txtYapilanIslem = new System.Windows.Forms.TextBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsEmirleri)).BeginInit();
            this.grpGuncelle.SuspendLayout();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Text = "İş Emri Takip";
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(1100, 52);
            this.lblBaslik.TabIndex = 0;
            //
            // lblToplam
            //
            this.lblToplam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblToplam.ForeColor = System.Drawing.Color.White;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblToplam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblToplam.Location = new System.Drawing.Point(20, 66);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(160, 56);
            this.lblToplam.TabIndex = 1;
            //
            // lblBekliyor
            //
            this.lblBekliyor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.lblBekliyor.ForeColor = System.Drawing.Color.White;
            this.lblBekliyor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBekliyor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBekliyor.Location = new System.Drawing.Point(190, 66);
            this.lblBekliyor.Name = "lblBekliyor";
            this.lblBekliyor.Size = new System.Drawing.Size(160, 56);
            this.lblBekliyor.TabIndex = 2;
            //
            // lblInceleniyor
            //
            this.lblInceleniyor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(111)))), ((int)(((byte)(145)))));
            this.lblInceleniyor.ForeColor = System.Drawing.Color.White;
            this.lblInceleniyor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblInceleniyor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInceleniyor.Location = new System.Drawing.Point(360, 66);
            this.lblInceleniyor.Name = "lblInceleniyor";
            this.lblInceleniyor.Size = new System.Drawing.Size(160, 56);
            this.lblInceleniyor.TabIndex = 3;
            //
            // lblParcaBekliyor
            //
            this.lblParcaBekliyor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(113)))));
            this.lblParcaBekliyor.ForeColor = System.Drawing.Color.White;
            this.lblParcaBekliyor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblParcaBekliyor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblParcaBekliyor.Location = new System.Drawing.Point(530, 66);
            this.lblParcaBekliyor.Name = "lblParcaBekliyor";
            this.lblParcaBekliyor.Size = new System.Drawing.Size(160, 56);
            this.lblParcaBekliyor.TabIndex = 4;
            //
            // lblTamamlandi
            //
            this.lblTamamlandi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.lblTamamlandi.ForeColor = System.Drawing.Color.White;
            this.lblTamamlandi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTamamlandi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTamamlandi.Location = new System.Drawing.Point(700, 66);
            this.lblTamamlandi.Name = "lblTamamlandi";
            this.lblTamamlandi.Size = new System.Drawing.Size(160, 56);
            this.lblTamamlandi.TabIndex = 5;
            //
            // lblDurumFiltre
            //
            this.lblDurumFiltre.Text = "Durum filtresi";
            this.lblDurumFiltre.AutoSize = true;
            this.lblDurumFiltre.Location = new System.Drawing.Point(20, 142);
            this.lblDurumFiltre.Name = "lblDurumFiltre";
            this.lblDurumFiltre.TabIndex = 6;
            //
            // cmbDurumFiltre
            //
            this.cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurumFiltre.Location = new System.Drawing.Point(112, 138);
            this.cmbDurumFiltre.Name = "cmbDurumFiltre";
            this.cmbDurumFiltre.Size = new System.Drawing.Size(160, 23);
            this.cmbDurumFiltre.TabIndex = 7;
            this.cmbDurumFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbDurumFiltre_SelectedIndexChanged);
            //
            // lblArama
            //
            this.lblArama.Text = "Ara (müşteri adı / seri no)";
            this.lblArama.AutoSize = true;
            this.lblArama.Location = new System.Drawing.Point(296, 142);
            this.lblArama.Name = "lblArama";
            this.lblArama.TabIndex = 8;
            //
            // txtArama
            //
            this.txtArama.Location = new System.Drawing.Point(460, 138);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(240, 23);
            this.txtArama.TabIndex = 9;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            //
            // btnCihazRaporu
            //
            this.btnCihazRaporu.Text = "Cihaz Raporu";
            this.btnCihazRaporu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnCihazRaporu.ForeColor = System.Drawing.Color.White;
            this.btnCihazRaporu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCihazRaporu.UseVisualStyleBackColor = false;
            this.btnCihazRaporu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCihazRaporu.Location = new System.Drawing.Point(950, 132);
            this.btnCihazRaporu.Name = "btnCihazRaporu";
            this.btnCihazRaporu.Size = new System.Drawing.Size(130, 34);
            this.btnCihazRaporu.TabIndex = 10;
            this.btnCihazRaporu.Click += new System.EventHandler(this.btnCihazRaporu_Click);
            //
            // dgvIsEmirleri
            //
            this.dgvIsEmirleri.AllowUserToAddRows = false;
            this.dgvIsEmirleri.AllowUserToDeleteRows = false;
            this.dgvIsEmirleri.ReadOnly = true;
            this.dgvIsEmirleri.MultiSelect = false;
            this.dgvIsEmirleri.RowHeadersVisible = false;
            this.dgvIsEmirleri.BackgroundColor = System.Drawing.Color.White;
            this.dgvIsEmirleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIsEmirleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIsEmirleri.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvIsEmirleri.Location = new System.Drawing.Point(20, 176);
            this.dgvIsEmirleri.Name = "dgvIsEmirleri";
            this.dgvIsEmirleri.Size = new System.Drawing.Size(1060, 290);
            this.dgvIsEmirleri.TabIndex = 11;
            this.dgvIsEmirleri.SelectionChanged += new System.EventHandler(this.dgvIsEmirleri_SelectionChanged);
            //
            // grpGuncelle
            //
            this.grpGuncelle.Controls.Add(this.lblSecilen);
            this.grpGuncelle.Controls.Add(this.lblYeniDurum);
            this.grpGuncelle.Controls.Add(this.cmbYeniDurum);
            this.grpGuncelle.Controls.Add(this.lblYapilanIslem);
            this.grpGuncelle.Controls.Add(this.txtYapilanIslem);
            this.grpGuncelle.Controls.Add(this.btnGuncelle);
            this.grpGuncelle.Text = "Seçilen İş Emrini Güncelle";
            this.grpGuncelle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGuncelle.Location = new System.Drawing.Point(20, 476);
            this.grpGuncelle.Name = "grpGuncelle";
            this.grpGuncelle.Size = new System.Drawing.Size(1060, 148);
            this.grpGuncelle.TabIndex = 12;
            //
            // lblSecilen
            //
            this.lblSecilen.Text = "";
            this.lblSecilen.Location = new System.Drawing.Point(16, 24);
            this.lblSecilen.Name = "lblSecilen";
            this.lblSecilen.Size = new System.Drawing.Size(1028, 38);
            this.lblSecilen.TabIndex = 0;
            //
            // lblYeniDurum
            //
            this.lblYeniDurum.Text = "Yeni Durum";
            this.lblYeniDurum.AutoSize = true;
            this.lblYeniDurum.Location = new System.Drawing.Point(16, 70);
            this.lblYeniDurum.Name = "lblYeniDurum";
            this.lblYeniDurum.TabIndex = 1;
            //
            // cmbYeniDurum
            //
            this.cmbYeniDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYeniDurum.Location = new System.Drawing.Point(16, 92);
            this.cmbYeniDurum.Name = "cmbYeniDurum";
            this.cmbYeniDurum.Size = new System.Drawing.Size(180, 23);
            this.cmbYeniDurum.TabIndex = 2;
            //
            // lblYapilanIslem
            //
            this.lblYapilanIslem.Text = "Yapılan İşlem (Tamamlandı ise zorunlu)";
            this.lblYapilanIslem.AutoSize = true;
            this.lblYapilanIslem.Location = new System.Drawing.Point(212, 70);
            this.lblYapilanIslem.Name = "lblYapilanIslem";
            this.lblYapilanIslem.TabIndex = 3;
            //
            // txtYapilanIslem
            //
            this.txtYapilanIslem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtYapilanIslem.Multiline = true;
            this.txtYapilanIslem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtYapilanIslem.Location = new System.Drawing.Point(212, 92);
            this.txtYapilanIslem.Name = "txtYapilanIslem";
            this.txtYapilanIslem.Size = new System.Drawing.Size(620, 42);
            this.txtYapilanIslem.TabIndex = 4;
            //
            // btnGuncelle
            //
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuncelle.Location = new System.Drawing.Point(850, 92);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(194, 42);
            this.btnGuncelle.TabIndex = 5;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            //
            // FrmTakip
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.lblBekliyor);
            this.Controls.Add(this.lblInceleniyor);
            this.Controls.Add(this.lblParcaBekliyor);
            this.Controls.Add(this.lblTamamlandi);
            this.Controls.Add(this.lblDurumFiltre);
            this.Controls.Add(this.cmbDurumFiltre);
            this.Controls.Add(this.lblArama);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.btnCihazRaporu);
            this.Controls.Add(this.dgvIsEmirleri);
            this.Controls.Add(this.grpGuncelle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(1100, 640);
            this.Name = "FrmTakip";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "İş Emri Takip";
            this.Load += new System.EventHandler(this.FrmTakip_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsEmirleri)).EndInit();
            this.grpGuncelle.ResumeLayout(false);
            this.grpGuncelle.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Label lblBekliyor;
        private System.Windows.Forms.Label lblInceleniyor;
        private System.Windows.Forms.Label lblParcaBekliyor;
        private System.Windows.Forms.Label lblTamamlandi;
        private System.Windows.Forms.Label lblDurumFiltre;
        private System.Windows.Forms.ComboBox cmbDurumFiltre;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnCihazRaporu;
        private System.Windows.Forms.DataGridView dgvIsEmirleri;
        private System.Windows.Forms.GroupBox grpGuncelle;
        private System.Windows.Forms.Label lblSecilen;
        private System.Windows.Forms.Label lblYeniDurum;
        private System.Windows.Forms.ComboBox cmbYeniDurum;
        private System.Windows.Forms.Label lblYapilanIslem;
        private System.Windows.Forms.TextBox txtYapilanIslem;
        private System.Windows.Forms.Button btnGuncelle;
    }
}
