namespace TeknikServisTakip.Models
{
    public class Bilgisayar : Cihaz
    {
        private int _ram;
        private string _islemci;

        public Bilgisayar(string marka, string model, string seriNo, int ram, string islemci)
            : this(0, marka, model, seriNo, ram, islemci)
        {
        }

        public Bilgisayar(int id, string marka, string model, string seriNo, int ram, string islemci)
            : base(id, marka, model, seriNo)
        {
            Ram = ram;
            Islemci = islemci;
        }

        // GB cinsinden
        public int Ram
        {
            get { return _ram; }
            set
            {
                if (value < 1 || value > 2048)
                    throw new IsKuraliHatasi("Bilgisayar için RAM bilgisi zorunludur (1-2048 GB).");
                _ram = value;
            }
        }

        public string Islemci
        {
            get { return _islemci; }
            set { _islemci = (value ?? "").Trim(); }
        }

        public override CihazTuru Tur
        {
            get { return CihazTuru.Bilgisayar; }
        }

        // Örnek: "16;Intel i5"
        public override string EkBilgi
        {
            get { return Ram + ";" + Islemci; }
        }

        public override string BilgiGetir()
        {
            string islemci = Islemci == "" ? "" : ", " + Islemci;
            return "Bilgisayar: " + base.BilgiGetir() + " - " + Ram + " GB RAM" + islemci;
        }

        public override string BakimOnerisi()
        {
            return "Fan ve toz temizliği yapılmalı, termal macun kontrol edilmeli.";
        }
    }
}
