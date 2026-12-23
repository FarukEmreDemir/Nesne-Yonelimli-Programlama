namespace TeknikServisTakip.Models
{
    public class Telefon : Cihaz
    {
        private string _isletimSistemi;

        public Telefon(string marka, string model, string seriNo, string isletimSistemi)
            : this(0, marka, model, seriNo, isletimSistemi)
        {
        }

        public Telefon(int id, string marka, string model, string seriNo, string isletimSistemi)
            : base(id, marka, model, seriNo)
        {
            IsletimSistemi = isletimSistemi;
        }

        public string IsletimSistemi
        {
            get { return _isletimSistemi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliHatasi("Telefon için işletim sistemi bilgisi zorunludur.");
                _isletimSistemi = value.Trim();
            }
        }

        public override CihazTuru Tur
        {
            get { return CihazTuru.Telefon; }
        }

        public override string EkBilgi
        {
            get { return IsletimSistemi; }
        }

        public override string BilgiGetir()
        {
            return "Telefon: " + base.BilgiGetir() + " - " + IsletimSistemi;
        }

        public override string BakimOnerisi()
        {
            return "Batarya sağlığı ve şarj soketi kontrol edilmeli.";
        }
    }
}
