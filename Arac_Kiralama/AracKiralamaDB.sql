IF DB_ID(N'AracKiralamaDB') IS NULL
BEGIN
    CREATE DATABASE AracKiralamaDB;
END
GO

USE AracKiralamaDB;
GO

IF OBJECT_ID(N'dbo.Kiralamalar', N'U') IS NOT NULL
    DROP TABLE dbo.Kiralamalar;
GO

IF OBJECT_ID(N'dbo.Araclar', N'U') IS NOT NULL
    DROP TABLE dbo.Araclar;
GO

CREATE TABLE dbo.Araclar (
    AracId INT IDENTITY(1,1) PRIMARY KEY,
    Marka NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Renk NVARCHAR(30) NOT NULL,
    UretimYili INT NOT NULL,
    GunlukUcret DECIMAL(10,2) NOT NULL CHECK (GunlukUcret > 0),
    KapiSayisi INT NOT NULL CHECK (KapiSayisi > 0),
    YakitTuru NVARCHAR(30) NOT NULL,
    VitesTuru NVARCHAR(30) NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT N'Müsait'
);
GO

CREATE TABLE dbo.Kiralamalar (
    KiralamaId INT IDENTITY(1,1) PRIMARY KEY,
    AracId INT NOT NULL,
    MusteriAdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    BaslangicTarihi DATETIME NOT NULL,
    GunSayisi INT NOT NULL CHECK (GunSayisi > 0),
    ToplamUcret DECIMAL(10,2) NOT NULL CHECK (ToplamUcret >= 0),
    TeslimDurumu NVARCHAR(20) NOT NULL DEFAULT N'Kirada',
    CONSTRAINT FK_Kiralamalar_Araclar FOREIGN KEY (AracId) REFERENCES dbo.Araclar(AracId)
);
GO

-- Örnek test verisi (Toyota Corolla)
INSERT INTO dbo.Araclar (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
VALUES (N'Toyota', N'Corolla', N'Beyaz', 2024, 1250.00, 4, N'Hibrit', N'Otomatik', N'Müsait');
GO