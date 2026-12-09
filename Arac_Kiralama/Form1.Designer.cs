namespace WindowsFormsApp6
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.txtRenk = new System.Windows.Forms.TextBox();
            this.nudUretimYili = new System.Windows.Forms.NumericUpDown();
            this.nudGunlukUcret = new System.Windows.Forms.NumericUpDown();
            this.nudKapiSayisi = new System.Windows.Forms.NumericUpDown();
            this.cmbYakitTuru = new System.Windows.Forms.ComboBox();
            this.cmbVitesTuru = new System.Windows.Forms.ComboBox();
            this.btnAracEkle = new System.Windows.Forms.Button();
            this.txtSecilenAracId = new System.Windows.Forms.TextBox();
            this.txtMusteri = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.nudGunSayisi = new System.Windows.Forms.NumericUpDown();
            this.lblSecilenArac = new System.Windows.Forms.Label();
            this.lblToplamUcret = new System.Windows.Forms.Label();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.btnKirala = new System.Windows.Forms.Button();
            this.btnTeslimAl = new System.Windows.Forms.Button();
            this.dgvAraclar = new System.Windows.Forms.DataGridView();
            this.dgvKiralamalar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunlukUcret)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMarka
            // 
            this.txtMarka.Location = new System.Drawing.Point(48, 35);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(100, 20);
            this.txtMarka.TabIndex = 0;
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(48, 61);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(100, 20);
            this.txtModel.TabIndex = 1;
            // 
            // txtRenk
            // 
            this.txtRenk.Location = new System.Drawing.Point(48, 87);
            this.txtRenk.Name = "txtRenk";
            this.txtRenk.Size = new System.Drawing.Size(100, 20);
            this.txtRenk.TabIndex = 2;
            // 
            // nudUretimYili
            // 
            this.nudUretimYili.Location = new System.Drawing.Point(236, 40);
            this.nudUretimYili.Maximum = new decimal(new int[] {
            2027,
            0,
            0,
            0});
            this.nudUretimYili.Minimum = new decimal(new int[] {
            1950,
            0,
            0,
            0});
            this.nudUretimYili.Name = "nudUretimYili";
            this.nudUretimYili.Size = new System.Drawing.Size(120, 20);
            this.nudUretimYili.TabIndex = 3;
            this.nudUretimYili.Value = new decimal(new int[] {
            1950,
            0,
            0,
            0});
            // 
            // nudGunlukUcret
            // 
            this.nudGunlukUcret.Location = new System.Drawing.Point(236, 89);
            this.nudGunlukUcret.Name = "nudGunlukUcret";
            this.nudGunlukUcret.Size = new System.Drawing.Size(120, 20);
            this.nudGunlukUcret.TabIndex = 4;
            // 
            // nudKapiSayisi
            // 
            this.nudKapiSayisi.Location = new System.Drawing.Point(236, 61);
            this.nudKapiSayisi.Name = "nudKapiSayisi";
            this.nudKapiSayisi.Size = new System.Drawing.Size(120, 20);
            this.nudKapiSayisi.TabIndex = 5;
            // 
            // cmbYakitTuru
            // 
            this.cmbYakitTuru.FormattingEnabled = true;
            this.cmbYakitTuru.Location = new System.Drawing.Point(34, 183);
            this.cmbYakitTuru.Name = "cmbYakitTuru";
            this.cmbYakitTuru.Size = new System.Drawing.Size(121, 21);
            this.cmbYakitTuru.TabIndex = 6;
            // 
            // cmbVitesTuru
            // 
            this.cmbVitesTuru.FormattingEnabled = true;
            this.cmbVitesTuru.Location = new System.Drawing.Point(178, 184);
            this.cmbVitesTuru.Name = "cmbVitesTuru";
            this.cmbVitesTuru.Size = new System.Drawing.Size(121, 21);
            this.cmbVitesTuru.TabIndex = 7;
            // 
            // btnAracEkle
            // 
            this.btnAracEkle.Location = new System.Drawing.Point(79, 305);
            this.btnAracEkle.Name = "btnAracEkle";
            this.btnAracEkle.Size = new System.Drawing.Size(167, 31);
            this.btnAracEkle.TabIndex = 8;
            this.btnAracEkle.Text = "Arac Ekle";
            this.btnAracEkle.UseVisualStyleBackColor = true;
            this.btnAracEkle.Click += new System.EventHandler(this.btnAracEkle_Click);
            // 
            // txtSecilenAracId
            // 
            this.txtSecilenAracId.Location = new System.Drawing.Point(473, 30);
            this.txtSecilenAracId.Name = "txtSecilenAracId";
            this.txtSecilenAracId.ReadOnly = true;
            this.txtSecilenAracId.Size = new System.Drawing.Size(100, 20);
            this.txtSecilenAracId.TabIndex = 9;
            // 
            // txtMusteri
            // 
            this.txtMusteri.Location = new System.Drawing.Point(473, 56);
            this.txtMusteri.Name = "txtMusteri";
            this.txtMusteri.Size = new System.Drawing.Size(100, 20);
            this.txtMusteri.TabIndex = 10;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(473, 82);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(100, 20);
            this.txtTelefon.TabIndex = 11;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Location = new System.Drawing.Point(421, 220);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(200, 20);
            this.dtpBaslangic.TabIndex = 12;
            // 
            // nudGunSayisi
            // 
            this.nudGunSayisi.Location = new System.Drawing.Point(421, 194);
            this.nudGunSayisi.Name = "nudGunSayisi";
            this.nudGunSayisi.Size = new System.Drawing.Size(120, 20);
            this.nudGunSayisi.TabIndex = 13;
            // 
            // lblSecilenArac
            // 
            this.lblSecilenArac.AutoSize = true;
            this.lblSecilenArac.Location = new System.Drawing.Point(470, 127);
            this.lblSecilenArac.Name = "lblSecilenArac";
            this.lblSecilenArac.Size = new System.Drawing.Size(75, 13);
            this.lblSecilenArac.TabIndex = 14;
            this.lblSecilenArac.Text = "Araç seçilmedi";
            // 
            // lblToplamUcret
            // 
            this.lblToplamUcret.AutoSize = true;
            this.lblToplamUcret.Location = new System.Drawing.Point(470, 149);
            this.lblToplamUcret.Name = "lblToplamUcret";
            this.lblToplamUcret.Size = new System.Drawing.Size(44, 13);
            this.lblToplamUcret.TabIndex = 15;
            this.lblToplamUcret.Text = "0,00 TL";
            // 
            // btnHesapla
            // 
            this.btnHesapla.Location = new System.Drawing.Point(394, 397);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(73, 46);
            this.btnHesapla.TabIndex = 16;
            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.UseVisualStyleBackColor = true;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // btnKirala
            // 
            this.btnKirala.Location = new System.Drawing.Point(473, 397);
            this.btnKirala.Name = "btnKirala";
            this.btnKirala.Size = new System.Drawing.Size(73, 46);
            this.btnKirala.TabIndex = 17;
            this.btnKirala.Text = "Kirala";
            this.btnKirala.UseVisualStyleBackColor = true;
            this.btnKirala.Click += new System.EventHandler(this.btnKirala_Click);
            // 
            // btnTeslimAl
            // 
            this.btnTeslimAl.Location = new System.Drawing.Point(552, 397);
            this.btnTeslimAl.Name = "btnTeslimAl";
            this.btnTeslimAl.Size = new System.Drawing.Size(73, 46);
            this.btnTeslimAl.TabIndex = 18;
            this.btnTeslimAl.Text = "Teslim Al";
            this.btnTeslimAl.UseVisualStyleBackColor = true;
            this.btnTeslimAl.Click += new System.EventHandler(this.btnTeslimAl_Click);
            // 
            // dgvAraclar
            // 
            this.dgvAraclar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAraclar.Location = new System.Drawing.Point(689, 31);
            this.dgvAraclar.Name = "dgvAraclar";
            this.dgvAraclar.Size = new System.Drawing.Size(1100, 271);
            this.dgvAraclar.TabIndex = 19;
            this.dgvAraclar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAraclar_CellClick);
            // 
            // dgvKiralamalar
            // 
            this.dgvKiralamalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKiralamalar.Location = new System.Drawing.Point(689, 327);
            this.dgvKiralamalar.Name = "dgvKiralamalar";
            this.dgvKiralamalar.Size = new System.Drawing.Size(1100, 306);
            this.dgvKiralamalar.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 21;
            this.label1.Text = "Marka";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 22;
            this.label2.Text = "Model";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 23;
            this.label3.Text = "Renk";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(408, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 24;
            this.label4.Text = "Araç ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(408, 63);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 13);
            this.label5.TabIndex = 25;
            this.label5.Text = "Musteri Adi";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(408, 87);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 13);
            this.label6.TabIndex = 26;
            this.label6.Text = "Telefon No";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(177, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 13);
            this.label7.TabIndex = 27;
            this.label7.Text = "Uretim Yili";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(172, 64);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 13);
            this.label8.TabIndex = 28;
            this.label8.Text = "Kapi Sayisi";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(160, 89);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 13);
            this.label9.TabIndex = 29;
            this.label9.Text = "Gunluk Ucret";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 645);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvKiralamalar);
            this.Controls.Add(this.dgvAraclar);
            this.Controls.Add(this.btnTeslimAl);
            this.Controls.Add(this.btnKirala);
            this.Controls.Add(this.btnHesapla);
            this.Controls.Add(this.lblToplamUcret);
            this.Controls.Add(this.lblSecilenArac);
            this.Controls.Add(this.nudGunSayisi);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtMusteri);
            this.Controls.Add(this.txtSecilenAracId);
            this.Controls.Add(this.btnAracEkle);
            this.Controls.Add(this.cmbVitesTuru);
            this.Controls.Add(this.cmbYakitTuru);
            this.Controls.Add(this.nudKapiSayisi);
            this.Controls.Add(this.nudGunlukUcret);
            this.Controls.Add(this.nudUretimYili);
            this.Controls.Add(this.txtRenk);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.txtMarka);
            this.Name = "Form1";
            this.Text = "V";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunlukUcret)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.TextBox txtRenk;
        private System.Windows.Forms.NumericUpDown nudUretimYili;
        private System.Windows.Forms.NumericUpDown nudGunlukUcret;
        private System.Windows.Forms.NumericUpDown nudKapiSayisi;
        private System.Windows.Forms.ComboBox cmbYakitTuru;
        private System.Windows.Forms.ComboBox cmbVitesTuru;
        private System.Windows.Forms.Button btnAracEkle;
        private System.Windows.Forms.TextBox txtSecilenAracId;
        private System.Windows.Forms.TextBox txtMusteri;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.NumericUpDown nudGunSayisi;
        private System.Windows.Forms.Label lblSecilenArac;
        private System.Windows.Forms.Label lblToplamUcret;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Button btnKirala;
        private System.Windows.Forms.Button btnTeslimAl;
        private System.Windows.Forms.DataGridView dgvAraclar;
        private System.Windows.Forms.DataGridView dgvKiralamalar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
    }
}

