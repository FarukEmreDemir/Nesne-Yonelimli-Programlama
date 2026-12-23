namespace TeknikServisTakip.Forms
{
    partial class FrmPersonel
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
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblPersonelNo = new System.Windows.Forms.Label();
            this.txtPersonelNo = new System.Windows.Forms.TextBox();
            this.lblUzmanlik = new System.Windows.Forms.Label();
            this.txtUzmanlik = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Text = "Personel Yönetimi";
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(900, 52);
            this.lblBaslik.TabIndex = 0;
            //
            // lblAdSoyad
            //
            this.lblAdSoyad.Text = "Ad Soyad *";
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(20, 72);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.TabIndex = 1;
            //
            // txtAdSoyad
            //
            this.txtAdSoyad.Location = new System.Drawing.Point(20, 92);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(250, 23);
            this.txtAdSoyad.TabIndex = 2;
            //
            // lblTelefon
            //
            this.lblTelefon.Text = "Telefon * (05xx xxx xx xx)";
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(20, 130);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.TabIndex = 3;
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(20, 150);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(250, 23);
            this.txtTelefon.TabIndex = 4;
            //
            // lblPersonelNo
            //
            this.lblPersonelNo.Text = "Personel No *";
            this.lblPersonelNo.AutoSize = true;
            this.lblPersonelNo.Location = new System.Drawing.Point(20, 188);
            this.lblPersonelNo.Name = "lblPersonelNo";
            this.lblPersonelNo.TabIndex = 5;
            //
            // txtPersonelNo
            //
            this.txtPersonelNo.Location = new System.Drawing.Point(20, 208);
            this.txtPersonelNo.Name = "txtPersonelNo";
            this.txtPersonelNo.Size = new System.Drawing.Size(250, 23);
            this.txtPersonelNo.TabIndex = 6;
            //
            // lblUzmanlik
            //
            this.lblUzmanlik.Text = "Uzmanlık *";
            this.lblUzmanlik.AutoSize = true;
            this.lblUzmanlik.Location = new System.Drawing.Point(20, 246);
            this.lblUzmanlik.Name = "lblUzmanlik";
            this.lblUzmanlik.TabIndex = 7;
            //
            // txtUzmanlik
            //
            this.txtUzmanlik.Location = new System.Drawing.Point(20, 266);
            this.txtUzmanlik.Name = "txtUzmanlik";
            this.txtUzmanlik.Size = new System.Drawing.Size(250, 23);
            this.txtUzmanlik.TabIndex = 8;
            //
            // btnKaydet
            //
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Location = new System.Drawing.Point(20, 356);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(120, 36);
            this.btnKaydet.TabIndex = 9;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Location = new System.Drawing.Point(150, 356);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(120, 36);
            this.btnTemizle.TabIndex = 10;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // dgvPersoneller
            //
            this.dgvPersoneller.AllowUserToAddRows = false;
            this.dgvPersoneller.AllowUserToDeleteRows = false;
            this.dgvPersoneller.ReadOnly = true;
            this.dgvPersoneller.MultiSelect = false;
            this.dgvPersoneller.RowHeadersVisible = false;
            this.dgvPersoneller.BackgroundColor = System.Drawing.Color.White;
            this.dgvPersoneller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPersoneller.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPersoneller.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPersoneller.Location = new System.Drawing.Point(290, 72);
            this.dgvPersoneller.Name = "dgvPersoneller";
            this.dgvPersoneller.Size = new System.Drawing.Size(590, 408);
            this.dgvPersoneller.TabIndex = 11;
            //
            // FrmPersonel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblPersonelNo);
            this.Controls.Add(this.txtPersonelNo);
            this.Controls.Add(this.lblUzmanlik);
            this.Controls.Add(this.txtUzmanlik);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.dgvPersoneller);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "FrmPersonel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Personel Yönetimi";
            this.Load += new System.EventHandler(this.FrmPersonel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblPersonelNo;
        private System.Windows.Forms.TextBox txtPersonelNo;
        private System.Windows.Forms.Label lblUzmanlik;
        private System.Windows.Forms.TextBox txtUzmanlik;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvPersoneller;
    }
}
