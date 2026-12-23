-- TeknikServisTakip - SQLite tablo oluşturma scripti
PRAGMA foreign_keys = ON;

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
);
