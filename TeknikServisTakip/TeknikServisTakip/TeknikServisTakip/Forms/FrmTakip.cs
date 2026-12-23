using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmTakip : Form
    {
        // i-İ ve ı-I harfleri İngilizce Windows'ta da doğru eşleşsin diye Türkçe kültür kullanılır.
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private List<IsEmri> _isEmirleri = new List<IsEmri>();

        public FrmTakip()
        {
            InitializeComponent();
        }

        private void FrmTakip_Load(object sender, EventArgs e)
        {
            cmbYeniDurum.Items.AddRange(DurumMetni.Hepsi);
            cmbDurumFiltre.Items.Add("Tümü");
            cmbDurumFiltre.Items.AddRange(DurumMetni.Hepsi);
            cmbDurumFiltre.SelectedIndex = 0;
            Yenile();
        }

        // Kayıtları veritabanından yeniden okur, dashboard'u ve listeyi günceller.
        private void Yenile()
        {
            try
            {
                _isEmirleri = Veritabani.IsEmirleriGetir();
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
            }

            lblToplam.Text = "Toplam\n" + _isEmirleri.Count;
            lblBekliyor.Text = "Bekliyor\n" + Say(IsEmriDurumu.Bekliyor);
            lblInceleniyor.Text = "İnceleniyor\n" + Say(IsEmriDurumu.Inceleniyor);
            lblParcaBekliyor.Text = "Parça Bekliyor\n" + Say(IsEmriDurumu.ParcaBekliyor);
            lblTamamlandi.Text = "Tamamlandı\n" + Say(IsEmriDurumu.Tamamlandi);

            Filtrele();
        }

        private int Say(IsEmriDurumu durum)
        {
            return _isEmirleri.Count(i => i.Durum == durum);
        }

        // Durum filtresi ve arama kutusu birlikte çalışır.
        private void Filtrele()
        {
            IEnumerable<IsEmri> sonuc = _isEmirleri;

            // 0. sıra "Tümü" olduğu için enum değeri = SelectedIndex - 1
            if (cmbDurumFiltre.SelectedIndex > 0)
            {
                var durum = (IsEmriDurumu)(cmbDurumFiltre.SelectedIndex - 1);
                sonuc = sonuc.Where(i => i.Durum == durum);
            }

            string aranan = txtArama.Text.Trim();
            if (aranan != "")
            {
                sonuc = sonuc.Where(i =>
                    i.Musteri.AdSoyad.ToUpper(Turkce).Contains(aranan.ToUpper(Turkce)) ||
                    i.Cihaz.SeriNo.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            dgvIsEmirleri.DataSource = sonuc.Select(i => new
            {
                i.Id,
                Musteri = i.Musteri.AdSoyad,
                Cihaz = i.Cihaz.Marka + " " + i.Cihaz.Model,
                i.Cihaz.SeriNo,
                Personel = i.Personel.AdSoyad,
                Ariza = i.ArizaAciklamasi,
                Durum = DurumMetni.Getir(i.Durum),
                Teslim = i.TeslimTarihi.ToString("dd.MM.yyyy"),
                Ucret = i.Ucret.ToString("N2", Turkce) + " TL",
                Islem = i.YapilanIslem
            }).ToList();

            dgvIsEmirleri.Columns["Id"].HeaderText = "No";
            dgvIsEmirleri.Columns["Id"].FillWeight = 35;
            dgvIsEmirleri.Columns["Musteri"].HeaderText = "Müşteri";
            dgvIsEmirleri.Columns["SeriNo"].HeaderText = "Seri No";
            dgvIsEmirleri.Columns["Ariza"].HeaderText = "Arıza";
            dgvIsEmirleri.Columns["Ariza"].FillWeight = 150;
            dgvIsEmirleri.Columns["Teslim"].HeaderText = "Teslim Tarihi";
            dgvIsEmirleri.Columns["Ucret"].HeaderText = "Tahmini Ücret";
            dgvIsEmirleri.Columns["Islem"].HeaderText = "Yapılan İşlem";

            dgvIsEmirleri.ClearSelection();
            SecimiGoster();
        }

        private IsEmri SeciliIsEmri()
        {
            if (dgvIsEmirleri.SelectedRows.Count == 0)
                return null;

            int id = (int)dgvIsEmirleri.SelectedRows[0].Cells["Id"].Value;
            return _isEmirleri.FirstOrDefault(i => i.Id == id);
        }

        private void SecimiGoster()
        {
            IsEmri secili = SeciliIsEmri();
            btnGuncelle.Enabled = secili != null;

            if (secili == null)
            {
                lblSecilen.Text = "Güncellemek için listeden bir iş emri seçiniz.";
                cmbYeniDurum.SelectedIndex = -1;
                txtYapilanIslem.Clear();
                return;
            }

            // Interface: cihazın türünü bilmeden bakım önerisi alınır.
            IBakimYapilabilir bakim = secili.Cihaz;
            lblSecilen.Text = "No " + secili.Id + "  |  " + secili.Cihaz.BilgiGetir()
                              + "\nBakım önerisi: " + bakim.BakimOnerisi();
            cmbYeniDurum.SelectedIndex = (int)secili.Durum;
            txtYapilanIslem.Text = secili.YapilanIslem;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            IsEmri secili = SeciliIsEmri();
            if (secili == null)
                return;

            try
            {
                secili.DurumDegistir((IsEmriDurumu)cmbYeniDurum.SelectedIndex, txtYapilanIslem.Text);
                Veritabani.IsEmriGuncelle(secili);
                Yenile();
                Mesaj.Bilgi("İş emri güncellendi.");
            }
            catch (IsKuraliHatasi ex)
            {
                Mesaj.Goster(ex);
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
                Yenile();   // Ekrandaki bilgi veritabanıyla aynı kalsın.
            }
        }

        // Polimorfizm: aynı BilgiGetir() çağrısı, nesnenin gerçek türüne göre farklı çalışır.
        private void btnCihazRaporu_Click(object sender, EventArgs e)
        {
            try
            {
                List<Cihaz> cihazlar = Veritabani.CihazlariGetir(0);
                var rapor = new StringBuilder();
                foreach (Cihaz cihaz in cihazlar)
                    rapor.AppendLine(cihaz.BilgiGetir());

                Mesaj.Bilgi(cihazlar.Count == 0 ? "Kayıtlı cihaz yok." : rapor.ToString());
            }
            catch (VeritabaniHatasi ex)
            {
                Mesaj.Goster(ex);
            }
        }

        private void dgvIsEmirleri_SelectionChanged(object sender, EventArgs e)
        {
            SecimiGoster();
        }

        private void cmbDurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }
    }
}
