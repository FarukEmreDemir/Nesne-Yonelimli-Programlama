using System;
using System.Linq;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmPersonel : Form
    {
        public FrmPersonel()
        {
            InitializeComponent();
        }

        private void FrmPersonel_Load(object sender, EventArgs e)
        {
            try
            {
                Listele();
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var personel = new Personel(txtAdSoyad.Text, txtTelefon.Text, txtPersonelNo.Text, txtUzmanlik.Text);
                Veritabani.PersonelEkle(personel);

                Listele();
                Temizle();
                Mesaj.Bilgi("Personel kaydedildi.");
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

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Listele()
        {
            dgvPersoneller.DataSource = Veritabani.PersonelleriGetir()
                .Select(p => new { p.Id, p.PersonelNo, p.AdSoyad, p.Telefon, p.Uzmanlik })
                .ToList();

            dgvPersoneller.Columns["Id"].HeaderText = "No";
            dgvPersoneller.Columns["Id"].FillWeight = 35;
            dgvPersoneller.Columns["PersonelNo"].HeaderText = "Personel No";
            dgvPersoneller.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            dgvPersoneller.Columns["Uzmanlik"].HeaderText = "Uzmanlık";
        }

        private void Temizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtPersonelNo.Clear();
            txtUzmanlik.Clear();
            txtAdSoyad.Focus();
        }
    }
}
