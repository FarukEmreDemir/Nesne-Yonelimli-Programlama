namespace TeknikServisTakip.Models
{
    public class Personel : Kisi
    {
        private string _personelNo;
        private string _uzmanlik;

        public Personel(string adSoyad, string telefon, string personelNo, string uzmanlik)
            : this(0, adSoyad, telefon, personelNo, uzmanlik)
        {
        }

        // Constructor zinciri: this(...) -> base(...) -> Kisi()
        public Personel(int id, string adSoyad, string telefon, string personelNo, string uzmanlik)
            : base(id, adSoyad, telefon)
        {
            PersonelNo = personelNo;
            Uzmanlik = uzmanlik;
        }

        public string PersonelNo
        {
            get { return _personelNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliHatasi("Personel numarası boş olamaz.");
                _personelNo = value.Trim();
            }
        }

        public string Uzmanlik
        {
            get { return _uzmanlik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliHatasi("Uzmanlık alanı boş olamaz.");
                _uzmanlik = value.Trim();
            }
        }

        public override string BilgiGetir()
        {
            return AdSoyad + " - " + Uzmanlik;
        }
    }
}
