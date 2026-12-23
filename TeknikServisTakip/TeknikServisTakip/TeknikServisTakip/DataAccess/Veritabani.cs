using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    /// <summary>Bütün SQL işlemleri bu sınıftadır; formlarda SQL veya bağlantı kodu yoktur.</summary>
    public static class Veritabani
    {
        private const string TarihBicimi = "yyyy-MM-dd";

        public static readonly string DosyaYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TeknikServis.db");

        private const string TabloSql = @"
CREATE TABLE IF NOT EXISTS Musteriler (
    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad  TEXT NOT NULL,
    Telefon  TEXT NOT NULL,
    Eposta   TEXT NOT NULL DEFAULT '',
    Adres    TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Personeller (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad    TEXT NOT NULL,
    Telefon    TEXT NOT NULL,
    PersonelNo TEXT NOT NULL UNIQUE,
    Uzmanlik   TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Cihazlar (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    MusteriId INTEGER NOT NULL,
    CihazTuru TEXT NOT NULL,
    Marka     TEXT NOT NULL,
    Model     TEXT NOT NULL,
    SeriNo    TEXT NOT NULL UNIQUE,
    EkBilgi   TEXT NOT NULL DEFAULT '',
    FOREIGN KEY (MusteriId) REFERENCES Musteriler(Id)
);

CREATE TABLE IF NOT EXISTS IsEmirleri (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    CihazId         INTEGER NOT NULL,
    PersonelId      INTEGER NOT NULL,
    ArizaAciklamasi TEXT NOT NULL,
    Durum           TEXT NOT NULL,
    TeslimTarihi    TEXT NOT NULL,
    TahminiUcret    REAL NOT NULL CHECK (TahminiUcret >= 0),
    YapilanIslem    TEXT NOT NULL DEFAULT '',
    FOREIGN KEY (CihazId) REFERENCES Cihazlar(Id),
    FOREIGN KEY (PersonelId) REFERENCES Personeller(Id)
);";

        // ---------- Bağlantı ----------

        private static SqliteConnection BaglantiAc()
        {
            var baglanti = new SqliteConnection("Data Source=" + DosyaYolu);
            baglanti.Open();
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = "PRAGMA foreign_keys = ON;";
                komut.ExecuteNonQuery();
            }
            return baglanti;
        }

        // Bağlantıyı açar, verilen işi yapar ve using sayesinde hata olsa bile kapatır.
        private static T Calistir<T>(Func<SqliteConnection, T> islem)
        {
            try
            {
                using (var baglanti = BaglantiAc())
                {
                    return islem(baglanti);
                }
            }
            catch (SqliteException ex)
            {
                string mesaj = "Veritabanı işlemi yapılamadı. Lütfen tekrar deneyiniz.";
                if (ex.Message.Contains("Cihazlar.SeriNo"))
                    mesaj = "Bu seri numarası ile kayıtlı bir cihaz zaten var.";
                else if (ex.Message.Contains("Personeller.PersonelNo"))
                    mesaj = "Bu personel numarası zaten kullanılıyor.";
                throw new VeritabaniHatasi(mesaj, ex);
            }
        }

        private static SqliteCommand KomutOlustur(SqliteConnection baglanti, string sql)
        {
            var komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            return komut;
        }

        /// <summary>Tabloları oluşturur; tablolar boşsa örnek kayıtları ekler.</summary>
        public static void Baslat()
        {
            Calistir(baglanti =>
            {
                using (var komut = KomutOlustur(baglanti, TabloSql))
                    return komut.ExecuteNonQuery();
            });

            if (PersonelleriGetir().Count == 0)
            {
                PersonelEkle(new Personel("Ahmet Yılmaz", "0532 111 22 33", "P001", "Bilgisayar Donanımı"));
                PersonelEkle(new Personel("Zeynep Kaya", "0533 222 33 44", "P002", "Telefon Tamiri"));
            }

            if (MusterileriGetir().Count == 0)
                OrnekKayitlariEkle();
        }

        // Program ilk açıldığında ekranlar boş görünmesin diye eklenen uydurma kayıtlar.
        private static void OrnekKayitlariEkle()
        {
            MusteriEkle(new Musteri("Elif Şahin", "0532 444 55 66", "elif@ornek.com", "Kadıköy / İstanbul"));
            MusteriEkle(new Musteri("Mehmet Çelik", "0541 333 22 11", "", "Pendik / İstanbul"));
            MusteriEkle(new Musteri("İrem Işık", "0555 987 65 43", "irem@ornek.com", "Maltepe / İstanbul"));

            // Id'leri veritabanı verdiği için kayıtlar geri okunur.
            List<Musteri> musteriler = MusterileriGetir();
            Musteri elif = musteriler.Find(m => m.AdSoyad == "Elif Şahin");
            Musteri mehmet = musteriler.Find(m => m.AdSoyad == "Mehmet Çelik");
            Musteri irem = musteriler.Find(m => m.AdSoyad == "İrem Işık");
            List<Personel> personeller = PersonelleriGetir();
            Personel ilk = personeller[0];
            Personel son = personeller[personeller.Count - 1];

            IsEmriEkle(new IsEmri(elif, new Bilgisayar("Lenovo", "ThinkPad E14", "LNV-2026-01", 16, "Intel i5"), ilk,
                "Bilgisayar açılmıyor, fan sesi geliyor.", IsEmriDurumu.Bekliyor, DateTime.Today, 1500.50m, ""));
            IsEmriEkle(new IsEmri(mehmet, new Telefon("Samsung", "Galaxy S23", "SMG-88213", "Android 14"), son,
                "Ekran kırık, dokunmatik çalışmıyor.", IsEmriDurumu.Tamamlandi, DateTime.Today.AddDays(-3), 4200m,
                "Ekran değiştirildi, test edildi."));
            IsEmriEkle(new IsEmri(irem, new Bilgisayar("HP", "Victus 15", "HPV-55120", 32, "Ryzen 7"), ilk,
                "Oyun oynarken aşırı ısınıp kapanıyor.", IsEmriDurumu.Inceleniyor, DateTime.Today.AddDays(-1), 900m, ""));
            IsEmriEkle(new IsEmri(irem, new Telefon("Apple", "iPhone 13", "APL-13-4471", "iOS 18"), son,
                "Batarya çok hızlı bitiyor, şişme var.", IsEmriDurumu.ParcaBekliyor, DateTime.Today.AddDays(-2), 2750m, ""));
        }

        // ---------- Müşteri ----------

        public static void MusteriEkle(Musteri musteri)
        {
            Calistir(baglanti =>
            {
                using (var komut = KomutOlustur(baglanti,
                    "INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres) " +
                    "VALUES (@adSoyad, @telefon, @eposta, @adres)"))
                {
                    komut.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                    komut.Parameters.AddWithValue("@telefon", musteri.Telefon);
                    komut.Parameters.AddWithValue("@eposta", musteri.Eposta);
                    komut.Parameters.AddWithValue("@adres", musteri.Adres);
                    return komut.ExecuteNonQuery();
                }
            });
        }

        public static List<Musteri> MusterileriGetir()
        {
            return Calistir(baglanti =>
            {
                var liste = new List<Musteri>();
                using (var komut = KomutOlustur(baglanti,
                    "SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY Id DESC"))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new Musteri(
                            Convert.ToInt32(okuyucu["Id"]),
                            okuyucu["AdSoyad"].ToString(),
                            okuyucu["Telefon"].ToString(),
                            okuyucu["Eposta"].ToString(),
                            okuyucu["Adres"].ToString()));
                    }
                }
                return liste;
            });
        }

        // ---------- Personel ----------

        public static void PersonelEkle(Personel personel)
        {
            Calistir(baglanti =>
            {
                using (var komut = KomutOlustur(baglanti,
                    "INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik) " +
                    "VALUES (@adSoyad, @telefon, @personelNo, @uzmanlik)"))
                {
                    komut.Parameters.AddWithValue("@adSoyad", personel.AdSoyad);
                    komut.Parameters.AddWithValue("@telefon", personel.Telefon);
                    komut.Parameters.AddWithValue("@personelNo", personel.PersonelNo);
                    komut.Parameters.AddWithValue("@uzmanlik", personel.Uzmanlik);
                    return komut.ExecuteNonQuery();
                }
            });
        }

        public static List<Personel> PersonelleriGetir()
        {
            return Calistir(baglanti =>
            {
                var liste = new List<Personel>();
                using (var komut = KomutOlustur(baglanti,
                    "SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller ORDER BY Id"))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new Personel(
                            Convert.ToInt32(okuyucu["Id"]),
                            okuyucu["AdSoyad"].ToString(),
                            okuyucu["Telefon"].ToString(),
                            okuyucu["PersonelNo"].ToString(),
                            okuyucu["Uzmanlik"].ToString()));
                    }
                }
                return liste;
            });
        }

        // ---------- Cihaz ----------

        /// <summary>Müşterinin cihazlarını getirir; musteriId 0 ise bütün cihazlar gelir.</summary>
        public static List<Cihaz> CihazlariGetir(int musteriId)
        {
            return Calistir(baglanti =>
            {
                // Polimorfizm: listede hem Bilgisayar hem Telefon nesneleri bulunur.
                var liste = new List<Cihaz>();
                using (var komut = KomutOlustur(baglanti,
                    "SELECT Id, CihazTuru, Marka, Model, SeriNo, EkBilgi FROM Cihazlar " +
                    "WHERE @musteriId = 0 OR MusteriId = @musteriId ORDER BY Id"))
                {
                    komut.Parameters.AddWithValue("@musteriId", musteriId);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            liste.Add(CihazOlustur(
                                Convert.ToInt32(okuyucu["Id"]),
                                okuyucu["CihazTuru"].ToString(),
                                okuyucu["Marka"].ToString(),
                                okuyucu["Model"].ToString(),
                                okuyucu["SeriNo"].ToString(),
                                okuyucu["EkBilgi"].ToString()));
                        }
                    }
                }
                return liste;
            });
        }

        // CihazTuru sütununa bakarak doğru alt sınıfın nesnesini üretir.
        private static Cihaz CihazOlustur(int id, string tur, string marka, string model,
                                          string seriNo, string ekBilgi)
        {
            if (tur == CihazTuru.Telefon.ToString())
                return new Telefon(id, marka, model, seriNo, ekBilgi);

            string[] parcalar = ekBilgi.Split(new[] { ';' }, 2);   // "16;Intel i5"
            return new Bilgisayar(id, marka, model, seriNo, int.Parse(parcalar[0]), parcalar[1]);
        }

        // ---------- İş emri ----------

        /// <summary>İş emrini kaydeder. Cihaz yeniyse (Id = 0) önce cihazı ekler.</summary>
        public static void IsEmriEkle(IsEmri isEmri)
        {
            Calistir(baglanti =>
            {
                // Transaction: iş emri eklenemezse cihaz kaydı da geri alınır.
                using (var transaction = baglanti.BeginTransaction())
                {
                    long cihazId = isEmri.Cihaz.Id;
                    if (cihazId == 0)
                        cihazId = CihazEkle(baglanti, transaction, isEmri.Cihaz, isEmri.Musteri.Id);

                    using (var komut = KomutOlustur(baglanti,
                        "INSERT INTO IsEmirleri (CihazId, PersonelId, ArizaAciklamasi, Durum, " +
                        "TeslimTarihi, TahminiUcret, YapilanIslem) " +
                        "VALUES (@cihazId, @personelId, @ariza, @durum, @teslim, @ucret, @islem)"))
                    {
                        komut.Transaction = transaction;
                        komut.Parameters.AddWithValue("@cihazId", cihazId);
                        komut.Parameters.AddWithValue("@personelId", isEmri.Personel.Id);
                        komut.Parameters.AddWithValue("@ariza", isEmri.ArizaAciklamasi);
                        komut.Parameters.AddWithValue("@durum", isEmri.Durum.ToString());
                        komut.Parameters.AddWithValue("@teslim",
                            isEmri.TeslimTarihi.ToString(TarihBicimi, CultureInfo.InvariantCulture));
                        komut.Parameters.AddWithValue("@ucret", (double)isEmri.Ucret);
                        komut.Parameters.AddWithValue("@islem", isEmri.YapilanIslem);
                        komut.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
            });
        }

        private static long CihazEkle(SqliteConnection baglanti, SqliteTransaction transaction,
                                      Cihaz cihaz, int musteriId)
        {
            // Aynı SeriNo ikinci kez eklenirse UNIQUE kısıtı hata verir,
            // Calistir metodu bunu anlaşılır mesaja çevirir.
            using (var komut = KomutOlustur(baglanti,
                "INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi) " +
                "VALUES (@musteriId, @tur, @marka, @model, @seriNo, @ekBilgi); " +
                "SELECT last_insert_rowid();"))
            {
                komut.Transaction = transaction;
                komut.Parameters.AddWithValue("@musteriId", musteriId);
                komut.Parameters.AddWithValue("@tur", cihaz.Tur.ToString());
                komut.Parameters.AddWithValue("@marka", cihaz.Marka);
                komut.Parameters.AddWithValue("@model", cihaz.Model);
                komut.Parameters.AddWithValue("@seriNo", cihaz.SeriNo);
                komut.Parameters.AddWithValue("@ekBilgi", cihaz.EkBilgi);
                return Convert.ToInt64(komut.ExecuteScalar());
            }
        }

        public static List<IsEmri> IsEmirleriGetir()
        {
            return Calistir(baglanti =>
            {
                var liste = new List<IsEmri>();
                using (var komut = KomutOlustur(baglanti, @"
SELECT i.Id, i.ArizaAciklamasi, i.Durum, i.TeslimTarihi, i.TahminiUcret, i.YapilanIslem,
       m.Id AS MusteriId, m.AdSoyad AS MusteriAd, m.Telefon AS MusteriTelefon, m.Eposta, m.Adres,
       c.Id AS CihazId, c.CihazTuru, c.Marka, c.Model, c.SeriNo, c.EkBilgi,
       p.Id AS PersonelId, p.AdSoyad AS PersonelAd, p.Telefon AS PersonelTelefon,
       p.PersonelNo, p.Uzmanlik
FROM IsEmirleri i
INNER JOIN Cihazlar c    ON c.Id = i.CihazId
INNER JOIN Musteriler m  ON m.Id = c.MusteriId
INNER JOIN Personeller p ON p.Id = i.PersonelId
ORDER BY i.Id DESC"))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        var musteri = new Musteri(
                            Convert.ToInt32(okuyucu["MusteriId"]), okuyucu["MusteriAd"].ToString(),
                            okuyucu["MusteriTelefon"].ToString(), okuyucu["Eposta"].ToString(),
                            okuyucu["Adres"].ToString());

                        var cihaz = CihazOlustur(
                            Convert.ToInt32(okuyucu["CihazId"]), okuyucu["CihazTuru"].ToString(),
                            okuyucu["Marka"].ToString(), okuyucu["Model"].ToString(),
                            okuyucu["SeriNo"].ToString(), okuyucu["EkBilgi"].ToString());

                        var personel = new Personel(
                            Convert.ToInt32(okuyucu["PersonelId"]), okuyucu["PersonelAd"].ToString(),
                            okuyucu["PersonelTelefon"].ToString(), okuyucu["PersonelNo"].ToString(),
                            okuyucu["Uzmanlik"].ToString());

                        liste.Add(new IsEmri(
                            Convert.ToInt32(okuyucu["Id"]), musteri, cihaz, personel,
                            okuyucu["ArizaAciklamasi"].ToString(),
                            (IsEmriDurumu)Enum.Parse(typeof(IsEmriDurumu), okuyucu["Durum"].ToString()),
                            DateTime.ParseExact(okuyucu["TeslimTarihi"].ToString(), TarihBicimi,
                                                CultureInfo.InvariantCulture),
                            Convert.ToDecimal(okuyucu["TahminiUcret"]),
                            okuyucu["YapilanIslem"].ToString()));
                    }
                }
                return liste;
            });
        }

        public static void IsEmriGuncelle(IsEmri isEmri)
        {
            Calistir(baglanti =>
            {
                using (var komut = KomutOlustur(baglanti,
                    "UPDATE IsEmirleri SET Durum = @durum, YapilanIslem = @islem WHERE Id = @id"))
                {
                    komut.Parameters.AddWithValue("@durum", isEmri.Durum.ToString());
                    komut.Parameters.AddWithValue("@islem", isEmri.YapilanIslem);
                    komut.Parameters.AddWithValue("@id", isEmri.Id);
                    return komut.ExecuteNonQuery();
                }
            });
        }
    }
}
