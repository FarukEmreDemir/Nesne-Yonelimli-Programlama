AKILLI TEKNİK SERVİS VE İŞ EMRİ TAKİP SİSTEMİ
C# Windows Forms (.NET 8) - Nesne Yönelimli Programlama Ödevi
Hazırlayan: Faruk Emre Demir

NASIL ÇALIŞTIRILIR
1. TeknikServisTakip.sln dosyasını Visual Studio 2022 (17.8 veya üstü) ile açın.
   ".NET masaüstü geliştirme" iş yükü kurulu olmalıdır.
2. İlk açılışta internet gerekir: Microsoft.Data.Sqlite paketi otomatik indirilir.
3. F5 ile çalıştırın. Veritabanı ilk açılışta kendiliğinden oluşur ve
   örnek personel, müşteri ve iş emirleri eklenir.
4. Yeni kayıt için önce Müşteri Yönetimi'nden müşteri ekleyin, sonra İş Emri Oluştur ekranını kullanın.

VERİTABANI
SQLite. Dosya: TeknikServisTakip\bin\Debug\net8.0-windows\TeknikServis.db
Aynı tabloların SQL scripti: veritabani_olustur.sql
Tablolar: Musteriler, Personeller, Cihazlar, IsEmirleri
İlişkiler: Musteriler 1-N Cihazlar, Cihazlar 1-N IsEmirleri, Personeller 1-N IsEmirleri

SINIFLAR VE KALITIM
Kisi (temel)              -> Musteri, Personel
Cihaz (abstract, temel)   -> Bilgisayar, Telefon
IBakimYapilabilir         -> Cihaz tarafından uygulanan interface
IsEmri                    -> Musteri, Cihaz ve Personel nesnelerini birlikte kullanır
CihazTuru, IsEmriDurumu   -> enum
Veritabani                -> bütün SQL işlemleri

KLASÖRLER
Models      Sınıflar, doğrulamalar ve iş kuralları
DataAccess  Veritabanı işlemleri
Forms       FrmAna, FrmMusteri, FrmPersonel, FrmIsEmri, FrmTakip
