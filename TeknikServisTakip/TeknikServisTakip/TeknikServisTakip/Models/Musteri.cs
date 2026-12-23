namespace TeknikServisTakip.Models
{
    public class Musteri : Kisi
    {
        private string _eposta;
        private string _adres;

        // Yeni kayıt: Id'yi veritabanı vereceği için 0 gönderilir.
        public Musteri(string adSoyad, string telefon, string eposta, string adres)
            : this(0, adSoyad, telefon, eposta, adres)
        {
        }

        // Veritabanından okunan kayıt
        public Musteri(int id, string adSoyad, string telefon, string eposta, string adres)
            : base(id, adSoyad, telefon)
        {
            Eposta = eposta;
            Adres = adres;
        }

        // E-posta isteğe bağlıdır; yazıldıysa biçimi kontrol edilir.
        public string Eposta
        {
            get { return _eposta; }
            set
            {
                string metin = (value ?? "").Trim();
                int at = metin.IndexOf('@');
                bool gecerli = at > 0
                               && metin.IndexOf('@', at + 1) < 0
                               && metin.LastIndexOf('.') > at + 1
                               && !metin.EndsWith(".")
                               && !metin.Contains(" ");

                if (metin != "" && !gecerli)
                    throw new IsKuraliHatasi("Geçerli bir e-posta adresi giriniz. Örnek: ad@site.com");
                _eposta = metin;
            }
        }

        public string Adres
        {
            get { return _adres; }
            set { _adres = (value ?? "").Trim(); }
        }
    }
}
