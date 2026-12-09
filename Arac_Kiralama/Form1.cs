using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        // Kendi SQL Server adını yaz (örnek: Server=.; veya Server=.\SQLEXPRESS;)
        private readonly string baglantiCumlesi =
            @"Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;";

        private int seciliAracId = 0;
        private decimal seciliAracGunlukUcret = 0m;
        private string seciliAracDurum = "";
        private string seciliAracMarka = "";
        private string seciliAracModel = "";
        private string seciliAracRenk = "";
        private int seciliAracYil = 0;
        private int seciliAracKapi = 0;
        private string seciliAracYakit = "";
        private string seciliAracVites = "";

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbYakitTuru.Items.Clear();
            cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
            if (cmbYakitTuru.Items.Count > 0) cmbYakitTuru.SelectedIndex = 0;

            cmbVitesTuru.Items.Clear();
            cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });
            if (cmbVitesTuru.Items.Count > 0) cmbVitesTuru.SelectedIndex = 0;

            nudUretimYili.Minimum = 1950;
            nudUretimYili.Maximum = DateTime.Now.Year + 1;
            nudUretimYili.Value = 2024;

            nudKapiSayisi.Minimum = 0;
            nudKapiSayisi.Maximum = 10;
            nudKapiSayisi.Value = 4;

            nudGunlukUcret.Minimum = 0;
            nudGunlukUcret.Maximum = 1000000;
            nudGunlukUcret.Value = 0;

            nudGunSayisi.Minimum = 0;
            nudGunSayisi.Maximum = 3650;
            nudGunSayisi.Value = 1;

            txtSecilenAracId.ReadOnly = true;
            lblSecilenArac.Text = "Araç seçilmedi";
            lblToplamUcret.Text = "0,00 TL";

            AraclariListele();
            KiralamalariListele();
        }

        private void AraclariListele()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT AracId, Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum FROM Araclar ORDER BY AracId DESC",
                    conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAraclar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araçlar listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiralamalariListele()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT KiralamaId, AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu FROM Kiralamalar ORDER BY KiralamaId DESC",
                    conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKiralamalar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralamalar listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarka.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Marka ve model alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(nudUretimYili.Text, out int uretimYili) || uretimYili < 1950 || uretimYili > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Geçerli bir üretim yılı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(nudGunlukUcret.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal gunlukUcret) || gunlukUcret <= 0)
            {
                MessageBox.Show("Günlük ücret 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(nudKapiSayisi.Text, out int kapiSayisi) || kapiSayisi <= 0)
            {
                MessageBox.Show("Geçerli bir kapı sayısı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string renk = string.IsNullOrWhiteSpace(txtRenk.Text) ? "Belirtilmemiş" : txtRenk.Text.Trim();
            string yakitTuru = cmbYakitTuru.SelectedItem?.ToString() ?? "Benzin";
            string vitesTuru = cmbVitesTuru.SelectedItem?.ToString() ?? "Manuel";

            Otomobil yeniOtomobil = new Otomobil(
                txtMarka.Text.Trim(),
                txtModel.Text.Trim(),
                renk,
                uretimYili,
                gunlukUcret,
                kapiSayisi,
                yakitTuru,
                vitesTuru
            );

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"INSERT INTO Araclar
                                   (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
                                   VALUES (@Marka, @Model, @Renk, @UretimYili, @GunlukUcret, @KapiSayisi, @YakitTuru, @VitesTuru, @Durum)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Marka", yeniOtomobil.Marka);
                        cmd.Parameters.AddWithValue("@Model", yeniOtomobil.Model);
                        cmd.Parameters.AddWithValue("@Renk", yeniOtomobil.Renk);
                        cmd.Parameters.AddWithValue("@UretimYili", yeniOtomobil.UretimYili);
                        cmd.Parameters.AddWithValue("@GunlukUcret", yeniOtomobil.GunlukUcret);
                        cmd.Parameters.AddWithValue("@KapiSayisi", yeniOtomobil.KapiSayisi);
                        cmd.Parameters.AddWithValue("@YakitTuru", yeniOtomobil.YakitTuru);
                        cmd.Parameters.AddWithValue("@VitesTuru", yeniOtomobil.VitesTuru);
                        cmd.Parameters.AddWithValue("@Durum", "Müsait");

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç eklendi.\n" + yeniOtomobil.AracBilgiGetir(), "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                AraclariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvAraclar.Rows[e.RowIndex];
            if (row.Cells["AracId"].Value == null || row.Cells["AracId"].Value == DBNull.Value) return;

            seciliAracId = Convert.ToInt32(row.Cells["AracId"].Value);
            SecilenAracBilgileriniGetir(seciliAracId);
        }

        private void SecilenAracBilgileriniGetir(int aracId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Araclar WHERE AracId = @AracId", conn))
                {
                    cmd.Parameters.AddWithValue("@AracId", aracId);
                    conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            seciliAracMarka = dr["Marka"].ToString();
                            seciliAracModel = dr["Model"].ToString();
                            seciliAracRenk = dr["Renk"].ToString();
                            seciliAracYil = Convert.ToInt32(dr["UretimYili"]);
                            seciliAracGunlukUcret = Convert.ToDecimal(dr["GunlukUcret"]);
                            seciliAracKapi = Convert.ToInt32(dr["KapiSayisi"]);
                            seciliAracYakit = dr["YakitTuru"].ToString();
                            seciliAracVites = dr["VitesTuru"].ToString();
                            seciliAracDurum = dr["Durum"].ToString();

                            txtSecilenAracId.Text = seciliAracId.ToString();
                            lblSecilenArac.Text = $"{seciliAracMarka} {seciliAracModel} ({seciliAracDurum}) - {seciliAracGunlukUcret:N2} TL/gün";
                            lblToplamUcret.Text = "0,00 TL";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçili araç bilgileri okunamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Otomobil SeciliOtomobilNesnesiOlustur()
        {
            return new Otomobil(
                seciliAracMarka,
                seciliAracModel,
                seciliAracRenk,
                seciliAracYil,
                seciliAracGunlukUcret,
                seciliAracKapi,
                seciliAracYakit,
                seciliAracVites
            );
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen önce bir araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gun = (int)nudGunSayisi.Value;
            if (gun <= 0)
            {
                MessageBox.Show("Gün sayısı en az 1 olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Otomobil oto = SeciliOtomobilNesnesiOlustur();
            decimal toplam = oto.KiralamaUcretiHesapla(gun);
            lblToplamUcret.Text = $"{toplam:N2} TL";
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen kiralanacak aracı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliAracDurum == "Kirada")
            {
                MessageBox.Show("Bu araç şu anda kiradadır, tekrar kiralanamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMusteri.Text))
            {
                MessageBox.Show("Müşteri adı soyadı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gun = (int)nudGunSayisi.Value;
            if (gun <= 0)
            {
                MessageBox.Show("Gün sayısı en az 1 olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Otomobil oto = SeciliOtomobilNesnesiOlustur();
            decimal toplamUcret = oto.KiralamaUcretiHesapla(gun);
            lblToplamUcret.Text = $"{toplamUcret:N2} TL";

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string insertSql = @"INSERT INTO Kiralamalar
                                               (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu)
                                               VALUES (@AracId, @MusteriAdSoyad, @Telefon, @BaslangicTarihi, @GunSayisi, @ToplamUcret, @TeslimDurumu)";

                            using (SqlCommand cmdInsert = new SqlCommand(insertSql, conn, tran))
                            {
                                cmdInsert.Parameters.AddWithValue("@AracId", seciliAracId);
                                cmdInsert.Parameters.AddWithValue("@MusteriAdSoyad", txtMusteri.Text.Trim());
                                cmdInsert.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                                cmdInsert.Parameters.AddWithValue("@BaslangicTarihi", dtpBaslangic.Value);
                                cmdInsert.Parameters.AddWithValue("@GunSayisi", gun);
                                cmdInsert.Parameters.AddWithValue("@ToplamUcret", toplamUcret);
                                cmdInsert.Parameters.AddWithValue("@TeslimDurumu", "Kirada");
                                cmdInsert.ExecuteNonQuery();
                            }

                            AracDurumGuncelle(seciliAracId, "Kirada", conn, tran);
                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show($"Kiralama tamamlandı. Toplam Ücret: {toplamUcret:N2} TL", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KiralamaAlanlariniTemizle();
                AraclariListele();
                KiralamalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen teslim alınacak aracı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliAracDurum != "Kirada")
            {
                MessageBox.Show("Seçilen araç zaten kirada değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string updateKiralama = @"UPDATE Kiralamalar
                                                    SET TeslimDurumu = N'Teslim Edildi'
                                                    WHERE AracId = @AracId AND TeslimDurumu = N'Kirada'";

                            using (SqlCommand cmdKiralama = new SqlCommand(updateKiralama, conn, tran))
                            {
                                cmdKiralama.Parameters.AddWithValue("@AracId", seciliAracId);
                                cmdKiralama.ExecuteNonQuery();
                            }

                            AracDurumGuncelle(seciliAracId, "Müsait", conn, tran);
                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Araç teslim alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SecilenAracBilgileriniGetir(seciliAracId);
                AraclariListele();
                KiralamalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AracDurumGuncelle(int aracId, string yeniDurum, SqlConnection conn, SqlTransaction tran)
        {
            string updateArac = "UPDATE Araclar SET Durum = @Durum WHERE AracId = @AracId";
            using (SqlCommand cmdArac = new SqlCommand(updateArac, conn, tran))
            {
                cmdArac.Parameters.AddWithValue("@Durum", yeniDurum);
                cmdArac.Parameters.AddWithValue("@AracId", aracId);
                cmdArac.ExecuteNonQuery();
            }
        }

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            nudUretimYili.Value = 2024;
            nudGunlukUcret.Value = 0;
            nudKapiSayisi.Value = 4;
            if (cmbYakitTuru.Items.Count > 0) cmbYakitTuru.SelectedIndex = 0;
            if (cmbVitesTuru.Items.Count > 0) cmbVitesTuru.SelectedIndex = 0;
            txtMarka.Focus();
        }

        private void KiralamaAlanlariniTemizle()
        {
            seciliAracId = 0;
            seciliAracDurum = "";
            txtSecilenAracId.Clear();
            lblSecilenArac.Text = "Araç seçilmedi";
            txtMusteri.Clear();
            txtTelefon.Clear();
            nudGunSayisi.Value = 1;
            dtpBaslangic.Value = DateTime.Now;
            lblToplamUcret.Text = "0,00 TL";
        }
    }
}