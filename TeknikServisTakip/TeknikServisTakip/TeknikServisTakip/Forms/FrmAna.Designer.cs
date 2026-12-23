namespace TeknikServisTakip.Forms
{
    partial class FrmAna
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
            this.btnMusteri = new System.Windows.Forms.Button();
            this.btnIsEmri = new System.Windows.Forms.Button();
            this.btnTakip = new System.Windows.Forms.Button();
            this.btnPersonel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Text = "Akıllı Teknik Servis ve İş Emri Takip Sistemi";
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(560, 52);
            this.lblBaslik.TabIndex = 0;
            //
            // btnMusteri
            //
            this.btnMusteri.Text = "Müşteri Yönetimi";
            this.btnMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.btnMusteri.ForeColor = System.Drawing.Color.White;
            this.btnMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteri.UseVisualStyleBackColor = false;
            this.btnMusteri.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMusteri.Location = new System.Drawing.Point(24, 82);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(248, 96);
            this.btnMusteri.TabIndex = 1;
            this.btnMusteri.Click += new System.EventHandler(this.btnMusteri_Click);
            //
            // btnIsEmri
            //
            this.btnIsEmri.Text = "İş Emri Oluştur";
            this.btnIsEmri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(111)))), ((int)(((byte)(145)))));
            this.btnIsEmri.ForeColor = System.Drawing.Color.White;
            this.btnIsEmri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIsEmri.UseVisualStyleBackColor = false;
            this.btnIsEmri.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnIsEmri.Location = new System.Drawing.Point(288, 82);
            this.btnIsEmri.Name = "btnIsEmri";
            this.btnIsEmri.Size = new System.Drawing.Size(248, 96);
            this.btnIsEmri.TabIndex = 2;
            this.btnIsEmri.Click += new System.EventHandler(this.btnIsEmri_Click);
            //
            // btnTakip
            //
            this.btnTakip.Text = "İş Emri Takip";
            this.btnTakip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnTakip.ForeColor = System.Drawing.Color.White;
            this.btnTakip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTakip.UseVisualStyleBackColor = false;
            this.btnTakip.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTakip.Location = new System.Drawing.Point(24, 198);
            this.btnTakip.Name = "btnTakip";
            this.btnTakip.Size = new System.Drawing.Size(248, 96);
            this.btnTakip.TabIndex = 3;
            this.btnTakip.Click += new System.EventHandler(this.btnTakip_Click);
            //
            // btnPersonel
            //
            this.btnPersonel.Text = "Personel Yönetimi";
            this.btnPersonel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnPersonel.ForeColor = System.Drawing.Color.White;
            this.btnPersonel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonel.UseVisualStyleBackColor = false;
            this.btnPersonel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPersonel.Location = new System.Drawing.Point(288, 198);
            this.btnPersonel.Name = "btnPersonel";
            this.btnPersonel.Size = new System.Drawing.Size(248, 96);
            this.btnPersonel.TabIndex = 4;
            this.btnPersonel.Click += new System.EventHandler(this.btnPersonel_Click);
            //
            // FrmAna
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(560, 330);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnMusteri);
            this.Controls.Add(this.btnIsEmri);
            this.Controls.Add(this.btnTakip);
            this.Controls.Add(this.btnPersonel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAna";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Teknik Servis Takip";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnMusteri;
        private System.Windows.Forms.Button btnIsEmri;
        private System.Windows.Forms.Button btnTakip;
        private System.Windows.Forms.Button btnPersonel;
    }
}
