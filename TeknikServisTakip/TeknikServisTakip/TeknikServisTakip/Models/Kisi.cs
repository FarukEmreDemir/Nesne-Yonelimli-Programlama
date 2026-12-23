using System.Diagnostics;
using System.Linq;

namespace TeknikServisTakip.Models
{
    /// <summary>Müşteri ve personelin ortak özelliklerini taşıyan temel sınıf.</summary>
    public class Kisi
    {
        // Kapsülleme: alanlar private, dışarıdan yalnızca property ile erişilir.
        private readonly int _id;
        private string _adSoyad;
        private string _telefon;

        // Parametresiz constructor
        public Kisi()
        {
            _adSoyad = "";
            _telefon = "";
            Debug.WriteLine(GetType().Name + " nesnesi oluşturuldu.");
        }

        // Parametreli constructor: önce this() ile parametresiz olanı çalıştırır.
        public Kisi(int id, string adSoyad, string telefon) : this()
        {
            _id = id;
            AdSoyad = adSoyad;   // Alan yerine property kullanılır ki kontroller çalışsın.
            Telefon = telefon;
        }

        public int Id
        {
            get { return _id; }
        }

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new IsKuraliHatasi("Ad soyad boş olamaz ve en az 3 karakter olmalıdır.");
                _adSoyad = value.Trim();
            }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { _telefon = TelefonuDuzenle(value); }
        }

        public virtual string BilgiGetir()
        {
            return AdSoyad + " (" + Telefon + ")";
        }

        // ComboBox nesneyi ekrana yazarken ToString() çağırır.
        public override string ToString()
        {
            return BilgiGetir();
        }

        // "+90 532 111 22 33", "532 111 22 33" gibi yazımları 05321112233 biçimine çevirir.
        private static string TelefonuDuzenle(string deger)
        {
            string metin = deger ?? "";
            bool gecersizKarakterVar = metin.Any(k => !"0123456789 +-()".Contains(k.ToString()));
            string rakamlar = new string(metin.Where(k => k >= '0' && k <= '9').ToArray());

            if (rakamlar.Length == 12 && rakamlar.StartsWith("90"))
                rakamlar = rakamlar.Substring(2);
            else if (rakamlar.Length == 11 && rakamlar.StartsWith("0"))
                rakamlar = rakamlar.Substring(1);

            bool hepsiAyni = rakamlar.Distinct().Count() <= 1;

            if (gecersizKarakterVar || rakamlar.Length != 10 || rakamlar[0] == '0' || hepsiAyni)
                throw new IsKuraliHatasi("Geçerli bir telefon numarası giriniz. Örnek: 0532 111 22 33");

            return "0" + rakamlar;
        }
    }
}
