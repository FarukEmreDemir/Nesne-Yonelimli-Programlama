using System;
using System.Globalization;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmIsEmri : Form
    {
        public FrmIsEmri()
        {
            InitializeComponent();
        }

        private void FrmIsEmri_Load(object sender, EventArgs e)
        {
            cmbCihazTuru.Items.AddRange(Enum.GetNames(typeof(CihazTuru)));
            cmbDurum.Items.AddRange(DurumMetni.Hepsi);

            try
            {
                cmbMusteri.DataSource = Veritabani.MusterileriGetir();
                cmbPersonel.DataSource = Veritabani.PersonelleriGetir();
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
            }

            Temizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            decimal ucret;
            if (!UcretiOku(out ucret))
            {
                Mesaj.Uyari("Tahmini ücret sayı olmalıdır. Örnek: 1500 veya 1500,50");
                txtUcret.Focus();
                return;
            }

            try
            {
                var isEmri = new IsEmri(
                    cmbMusteri.SelectedItem as Musteri,
                    CihaziHazirla(),
                    cmbPersonel.SelectedItem as Personel,
                    txtArizaAciklamasi.Text,
                    (IsEmriDurumu)cmbDurum.SelectedIndex,
                    dtpTeslimTarihi.Value.Date,
                    ucret,
                    txtYapilanIslem.Text);

                Veritabani.IsEmriEkle(isEmri);
                Temizle();
                Mesaj.Bilgi("İş emri oluşturuldu.");
            }
            catch (IsKuraliHatasi ex)
            {
                Mesaj.Goster(ex);
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
            }
        }

        // Kayıtlı cihaz seçildiyse onu döndürür; değilse türe göre yeni nesne oluşturur.
        private Cihaz CihaziHazirla()
        {
            if (cmbMusteri.SelectedItem == null)
                throw new IsKuraliHatasi("Lütfen bir müşteri seçiniz.");

            if (rdoKayitliCihaz.Checked)
                return cmbKayitliCihaz.SelectedItem as Cihaz;

            if (cmbCihazTuru.SelectedIndex == (int)CihazTuru.Telefon)
                return new Telefon(txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtIsletimSistemi.Text);

            int ram;
            if (!int.TryParse(txtRam.Text.Trim(), out ram))
                throw new IsKuraliHatasi("RAM bilgisi zorunludur ve tam sayı olmalıdır. Örnek: 16");

            return new Bilgisayar(txtMarka.Text, txtModel.Text, txtSeriNo.Text, ram, txtIslemci.Text);
        }

        // Binlik ayırıcı kabul edilmez; yoksa "1500.50" yazısı 150050 olarak okunurdu.
        private bool UcretiOku(out decimal ucret)
        {
            return decimal.TryParse(txtUcret.Text.Trim(),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                new CultureInfo("tr-TR"), out ucret);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void cmbCihazTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            CihazAlanlariniAyarla();
        }

        private void rdoYeniCihaz_CheckedChanged(object sender, EventArgs e)
        {
            CihazAlanlariniAyarla();
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            KayitliCihazlariGetir();
        }

        private void KayitliCihazlariGetir()
        {
            var musteri = cmbMusteri.SelectedItem as Musteri;
            cmbKayitliCihaz.DataSource = null;
            if (musteri == null)
                return;

            try
            {
                cmbKayitliCihaz.DataSource = Veritabani.CihazlariGetir(musteri.Id);
                cmbKayitliCihaz.SelectedIndex = -1;
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
            }
        }

        // Seçime göre yalnızca gerekli alanları açar.
        private void CihazAlanlariniAyarla()
        {
            bool yeni = rdoYeniCihaz.Checked;
            bool telefon = cmbCihazTuru.SelectedIndex == (int)CihazTuru.Telefon;

            cmbKayitliCihaz.Enabled = !yeni;
            cmbCihazTuru.Enabled = yeni;
            txtMarka.Enabled = yeni;
            txtModel.Enabled = yeni;
            txtSeriNo.Enabled = yeni;
            txtRam.Enabled = yeni && !telefon;
            txtIslemci.Enabled = yeni && !telefon;
            txtIsletimSistemi.Enabled = yeni && telefon;
        }

        private void Temizle()
        {
            cmbMusteri.SelectedIndex = -1;
            cmbPersonel.SelectedIndex = -1;
            rdoYeniCihaz.Checked = true;
            cmbCihazTuru.SelectedIndex = 0;
            txtMarka.Clear();
            txtModel.Clear();
            txtSeriNo.Clear();
            txtRam.Clear();
            txtIslemci.Clear();
            txtIsletimSistemi.Clear();
            txtArizaAciklamasi.Clear();
            txtUcret.Clear();
            txtYapilanIslem.Clear();
            cmbDurum.SelectedIndex = 0;
            dtpTeslimTarihi.Value = DateTime.Today;
            KayitliCihazlariGetir();
            CihazAlanlariniAyarla();
            cmbMusteri.Focus();
        }
    }
}
