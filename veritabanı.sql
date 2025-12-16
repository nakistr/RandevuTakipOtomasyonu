
CREATE DATABASE RandevuTakipDB;
GO
USE RandevuTakipDB;
GO


CREATE TABLE Musteriler (
    MusteriID INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(50),
    Soyad NVARCHAR(50),
    TCNo CHAR(11), 
    Telefon NVARCHAR(15),
    KayitTarihi DATETIME DEFAULT GETDATE()
);


CREATE TABLE Randevular (
    RandevuID INT PRIMARY KEY IDENTITY(1,1),
    MusteriID INT, 
    RandevuTarihi DATE,
    RandevuSaati TIME,
    IslemTuru NVARCHAR(50), 
    Aciklama NVARCHAR(200),
    Durum NVARCHAR(20) DEFAULT 'Aktif', 
    FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID)
);