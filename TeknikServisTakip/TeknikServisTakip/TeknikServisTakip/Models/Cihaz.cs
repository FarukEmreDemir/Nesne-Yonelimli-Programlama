using System.Diagnostics;
using System.Linq;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Bütün cihazların temel sınıfı. abstract olduğu için "new Cihaz()" yazılamaz;
    /// yalnızca Bilgisayar ve Telefon gibi alt sınıfların nesnesi oluşturulur.
    /// </summary>
    public abstract class Cihaz : IBakimYapilabilir
    {
        private readonly int _id;
        private string _marka;
        private string _model;
        private string _seriNo;

        protected Cihaz()
        {
            Debug.WriteLine(GetType().Name + " nesnesi oluşturuldu.");
        }

        protected Cihaz(int id, string marka, string model, string seriNo) : this()
        {
            _id = id;
            Marka = marka;
            Model = model;
            SeriNo = seriNo;
        }

        // FINALIZER (DESTRUCTOR) - YALNIZCA EĞİTİM AMAÇLIDIR.
        // Garbage Collector nesneyi bellekten temizlerken çalışır. Ne zaman çalışacağı,
        // hatta program kapanmadan önce çalışıp çalışmayacağı GARANTİ EDİLMEZ.
        // Bu yüzden veritabanı bağlantısı gibi kaynaklar burada değil, using/Dispose ile
        // kapatılır (bkz. DataAccess/Veritabani.cs).
        ~Cihaz()
        {
            Debug.WriteLine("Cihaz nesnesi bellekten temizlendi: " + _seriNo);
        }

        public int Id
        {
            get { return _id; }
        }

        public string Marka
        {
            get { return _marka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliHatasi("Marka boş olamaz.");
                _marka = value.Trim();
            }
        }

        public string Model
        {
            get { return _model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new IsKuraliHatasi("Model boş olamaz.");
                _model = value.Trim();
            }
        }

        // Veri gizleme: private set sayesinde seri no yalnızca constructor'da belirlenir,
        // cihaz.SeriNo = "..." yazılırsa program derlenmez.
        public string SeriNo
        {
            get { return _seriNo; }
            private set
            {
                string metin = (value ?? "").Trim().ToUpperInvariant();
                bool karakterlerUygun = metin.All(k => (k >= 'A' && k <= 'Z') || (k >= '0' && k <= '9') || k == '-');

                if (metin.Length < 5 || metin.Length > 20 || !karakterlerUygun)
                    throw new IsKuraliHatasi(
                        "Seri numarası 5-20 karakter olmalı; yalnızca İngilizce harf, rakam ve tire içermelidir.");
                _seriNo = metin;
            }
        }

        // Alt sınıfların doldurmak zorunda olduğu bilgiler
        public abstract CihazTuru Tur { get; }
        public abstract string EkBilgi { get; }   // Veritabanındaki EkBilgi sütununa yazılır.
        public abstract string BakimOnerisi();

        public virtual string BilgiGetir()
        {
            return Marka + " " + Model + " [" + SeriNo + "]";
        }

        public override string ToString()
        {
            return BilgiGetir();
        }
    }
}
