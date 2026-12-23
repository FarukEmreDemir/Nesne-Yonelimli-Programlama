using System;
using System.Linq;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmMusteri : Form
    {
        public FrmMusteri()
        {
            InitializeComponent();
        }

        private void FrmMusteri_Load(object sender, EventArgs e)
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
                // Kurallar Musteri/Kisi property'lerinde kontrol edilir.
                var musteri = new Musteri(txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text, txtAdres.Text);
                Veritabani.MusteriEkle(musteri);

                Listele();
                Temizle();
                Mesaj.Bilgi("Müşteri kaydedildi.");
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
            dgvMusteriler.DataSource = Veritabani.MusterileriGetir()
                .Select(m => new { m.Id, m.AdSoyad, m.Telefon, m.Eposta, m.Adres })
                .ToList();

            dgvMusteriler.Columns["Id"].HeaderText = "No";
            dgvMusteriler.Columns["Id"].FillWeight = 35;
            dgvMusteriler.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            dgvMusteriler.Columns["Eposta"].HeaderText = "E-posta";
        }

        private void Temizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            txtAdSoyad.Focus();
        }
    }
}
