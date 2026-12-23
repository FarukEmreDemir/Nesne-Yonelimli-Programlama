namespace TeknikServisTakip.Forms
{
    partial class FrmMusteri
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
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Text = "Müşteri Yönetimi";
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
            // lblEposta
            //
            this.lblEposta.Text = "E-posta";
            this.lblEposta.AutoSize = true;
            this.lblEposta.Location = new System.Drawing.Point(20, 188);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.TabIndex = 5;
            //
            // txtEposta
            //
            this.txtEposta.Location = new System.Drawing.Point(20, 208);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(250, 23);
            this.txtEposta.TabIndex = 6;
            //
            // lblAdres
            //
            this.lblAdres.Text = "Adres";
            this.lblAdres.AutoSize = true;
            this.lblAdres.Location = new System.Drawing.Point(20, 246);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.TabIndex = 7;
            //
            // txtAdres
            //
            this.txtAdres.Multiline = true;
            this.txtAdres.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAdres.Location = new System.Drawing.Point(20, 266);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(250, 70);
            this.txtAdres.TabIndex = 8;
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
            // dgvMusteriler
            //
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.AllowUserToDeleteRows = false;
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.MultiSelect = false;
            this.dgvMusteriler.RowHeadersVisible = false;
            this.dgvMusteriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMusteriler.Location = new System.Drawing.Point(290, 72);
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.Size = new System.Drawing.Size(590, 408);
            this.dgvMusteriler.TabIndex = 11;
            //
            // FrmMusteri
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
            this.Controls.Add(this.lblEposta);
            this.Controls.Add(this.txtEposta);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.dgvMusteriler);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "FrmMusteri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Müşteri Yönetimi";
            this.Load += new System.EventHandler(this.FrmMusteri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvMusteriler;
    }
}
