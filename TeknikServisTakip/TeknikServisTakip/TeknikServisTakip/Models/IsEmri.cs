using System;

namespace TeknikServisTakip.Models
{
    /// <summary>Müşteri, cihaz ve personel nesnelerini bir araya getiren iş emri.</summary>
    public class IsEmri
    {
        private readonly int _id;
        private readonly Musteri _musteri;
        private readonly Cihaz _cihaz;
        private readonly Personel _personel;
        private string _arizaAciklamasi;
        private IsEmriDurumu _durum;
        private decimal _ucret;
        private string _yapilanIslem;

        public IsEmri(Musteri musteri, Cihaz cihaz, Personel personel, string arizaAciklamasi,
                      IsEmriDurumu durum, DateTime teslimTarihi, decimal ucret, string yapilanIslem)
            : this(0, musteri, cihaz, personel, arizaAciklamasi, durum, teslimTarihi, ucret, yapilanIslem)
        {
        }

        public IsEmri(int id, Musteri musteri, Cihaz cihaz, Personel personel, string arizaAciklamasi,
                      IsEmriDurumu durum, DateTime teslimTarihi, decimal ucret, string yapilanIslem)
        {
            if (musteri == null) throw new IsKuraliHatasi("Lütfen bir müşteri seçiniz.");
            if (cihaz == null) throw new IsKuraliHatasi("Lütfen bir cihaz seçiniz.");
            if (personel == null) throw new IsKuraliHatasi("Lütfen bir personel seçiniz.");

            _id = id;
            _musteri = musteri;
            _cihaz = cihaz;
            _personel = personel;
            ArizaAciklamasi = arizaAciklamasi;
            TeslimTarihi = teslimTarihi;
            Ucret = ucret;
            DurumDegistir(durum, yapilanIslem);
        }

        public int Id { get { return _id; } }
        public Musteri Musteri { get { return _musteri; } }
        public Cihaz Cihaz { get { return _cihaz; } }
        public Personel Personel { get { return _personel; } }
        public DateTime TeslimTarihi { get; private set; }

        public string ArizaAciklamasi
        {
            get { return _arizaAciklamasi; }
            set
            {
                string metin = (value ?? "").Trim();
                if (metin.Length < 10)
                    throw new IsKuraliHatasi("Arıza açıklaması en az 10 karakter olmalıdır.");
                _arizaAciklamasi = metin;
            }
        }

        public decimal Ucret
        {
            get { return _ucret; }
            set
            {
                if (value < 0)
                    throw new IsKuraliHatasi("Tahmini ücret 0'dan küçük olamaz.");
                _ucret = value;
            }
        }

        // Veri gizleme: durum ve yapılan işlemin set'i yoktur.
        // Değiştirmenin tek yolu kuralları denetleyen DurumDegistir metodudur.
        public IsEmriDurumu Durum { get { return _durum; } }
        public string YapilanIslem { get { return _yapilanIslem; } }

        public void DurumDegistir(IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            string islem = (yapilanIslem ?? "").Trim();

            // Yalnızca "Bekliyor" engellenseydi Tamamlandı -> İnceleniyor -> Bekliyor
            // yoluyla kural aşılabilirdi. Bu yüzden tamamlanan iş emri geri alınamaz.
            if (_durum == IsEmriDurumu.Tamamlandi && yeniDurum != IsEmriDurumu.Tamamlandi)
                throw new IsKuraliHatasi("Tamamlanmış bir iş emri tekrar "
                                         + DurumMetni.Getir(yeniDurum) + " durumuna alınamaz.");

            if (yeniDurum == IsEmriDurumu.Tamamlandi && islem == "")
                throw new IsKuraliHatasi("İş emri tamamlanırken Yapılan İşlem alanı boş bırakılamaz.");

            _durum = yeniDurum;
            _yapilanIslem = islem;
        }
    }
}
