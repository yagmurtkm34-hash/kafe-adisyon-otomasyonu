CREATE DATABASE KafeAdisyonDB;
GO

USE KafeAdisyonDB;
GO

CREATE TABLE Masalar (
    MasaID INT PRIMARY KEY IDENTITY(1,1),
    MasaAdi NVARCHAR(50) NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT 'Boş'
    );

CREATE TABLE Urunler (
    UrunID INT PRIMARY KEY IDENTITY(1,1),
    UrunAdi NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NOT NULL,
    Fiyat DECIMAL(10,2) NOT NULL
    );

CREATE TABLE Adisyonlar (
    AdisyonID INT PRIMARY KEY IDENTITY(1,1),
    MasaID INT NOT NULL FOREIGN KEY REFERENCES Masalar(MasaID),
    UrunID INT NOT NULL FOREIGN KEY REFERENCES Urunler(UrunID),
    Adet INT NOT NULL,
    ToplamTutar DECIMAL(10,2) NOT NULL,
    SiparisTarihi DATETIME NOT NULL DEFAULT GETDATE(),
    OdendiMi BIT NOT NULL DEFAULT 0 -- 0: Ödenmedi (Aktif), 1: Ödendi
);
GO

CREATE INDEX IX_UrunAdi ON Urunler(UrunAdi);
CREATE INDEX IX_Kategori ON Urunler(Kategori);
GO

CREATE TRIGGER trg_MasaDoldur
ON Adisyonlar
AFTER INSERT
AS
BEGIN
    UPDATE Masalar
    SET Durum = 'Dolu'
    FROM Masalar m
    INNER JOIN inserted i ON m.MasaID = i.MasaID
    WHERE i.OdendiMi = 0;
END;
GO

CREATE TRIGGER trg_MasaBosalt
ON Adisyonlar
AFTER UPDATE
AS
BEGIN
    UPDATE m
    SET m.Durum = 'Boş'
    FROM Masalar m
    INNER JOIN inserted i ON m.MasaID = i.MasaID
    WHERE NOT EXISTS (
        SELECT 1 FROM Adisyonlar a 
        WHERE a.MasaID = m.MasaID AND a.OdendiMi = 0
    );
END;
GO

INSERT INTO Masalar (MasaAdi, Durum) VALUES 
('Masa 1', 'Boş'), ('Masa 2', 'Boş'), ('Masa 3', 'Boş'), ('Bahçe 1', 'Boş'), ('Bahçe 2', 'Boş');

INSERT INTO Urunler (UrunAdi, Kategori, Fiyat) VALUES 
('Türk Kahvesi', 'Sıcak İçecek', 65.00),
('Latte', 'Sıcak İçecek', 95.00),
('Ice Americano', 'Soğuk İçecek', 90.00),
('San Sebastian Cheesecake', 'Tatlı', 145.00),
('Kaşarlı Tost', 'Yiyecek', 110.00);
GO


/* Ürün CRUD işlemleri */
CREATE PROCEDURE sp_UrunEkle
    @UrunAdi NVARCHAR(100),
    @Kategori NVARCHAR(50),
    @Fiyat DECIMAL(10,2)
AS
BEGIN
    INSERT INTO Urunler (UrunAdi, Kategori, Fiyat)
    VALUES (@UrunAdi, @Kategori, @Fiyat);
END;
GO

CREATE PROCEDURE sp_UrunListele
AS
BEGIN
    SELECT UrunID, UrunAdi, Kategori, Fiyat
    FROM Urunler
    ORDER BY UrunID DESC;
END;
GO

CREATE PROCEDURE sp_UrunGuncelle
    @UrunID INT,
    @UrunAdi NVARCHAR(100),
    @Kategori NVARCHAR(50),
    @Fiyat DECIMAL(10,2)
AS
BEGIN
    UPDATE Urunler
    SET UrunAdi = @UrunAdi, Kategori = @Kategori, Fiyat = @Fiyat
    WHERE UrunID = @UrunID;
END;
GO

CREATE PROCEDURE sp_UrunSil
    @UrunID INT
AS
BEGIN
    DELETE FROM Urunler WHERE UrunID = @UrunID;
END;
GO

/* Masa ve adisyon CRUD işlemleri */
CREATE PROCEDURE sp_MasaEkle
    @MasaAdi NVARCHAR(50)
AS
BEGIN
    INSERT INTO Masalar(MasaAdi)
    VALUES(@MasaAdi);
END;
GO

CREATE PROCEDURE sp_MasaGuncelle
    @MasaID INT,
    @MasaAdi NVARCHAR(50)
AS
BEGIN
    UPDATE Masalar
    SET MasaAdi = @MasaAdi
    WHERE MasaID = @MasaID;
END;
GO

CREATE PROCEDURE sp_MasaListele
AS
BEGIN
    SELECT MasaID, MasaAdi, Durum
    FROM Masalar
    ORDER BY MasaID;
END;
GO

CREATE PROCEDURE sp_MasaSil
    @MasaID INT
AS
BEGIN
    DELETE FROM Masalar
    WHERE MasaID = @MasaID;
END;
GO

CREATE PROCEDURE sp_SiparisEkle
    @MasaID INT,
    @UrunID INT,
    @Adet INT
AS
BEGIN
    DECLARE @BirimFiyat DECIMAL(10,2);
    SELECT @BirimFiyat = Fiyat FROM Urunler WHERE UrunID = @UrunID;

    INSERT INTO Adisyonlar (MasaID, UrunID, Adet, ToplamTutar, OdendiMi)
    VALUES (@MasaID, @UrunID, @Adet, @BirimFiyat * @Adet, 0);
END;
GO

CREATE PROCEDURE sp_MasaAdisyonListele
    @MasaID INT
AS
BEGIN
    SELECT a.AdisyonID, m.MasaAdi, u.UrunAdi, a.Adet, a.ToplamTutar, a.SiparisTarihi, a.OdendiMi
    FROM Adisyonlar a
    INNER JOIN Masalar m ON a.MasaID = m.MasaID
    INNER JOIN Urunler u ON a.UrunID = u.UrunID
    WHERE a.MasaID = @MasaID AND a.OdendiMi = 0;
END;
GO

CREATE PROCEDURE sp_HesapKapat
    @MasaID INT
AS
BEGIN
    UPDATE Adisyonlar
    SET OdendiMi = 1
    WHERE MasaID = @MasaID AND OdendiMi = 0;
END;
GO

/* Özel sorgular */
CREATE PROCEDURE sp_EnPahaliUrun
AS
BEGIN
    SELECT TOP 1 UrunID, UrunAdi, Kategori, Fiyat
    FROM Urunler
    ORDER BY Fiyat DESC;
END;
GO

CREATE PROCEDURE sp_EnCokSatanUrun
AS
BEGIN
    SELECT TOP 1 u.UrunAdi, u.Kategori, SUM(a.Adet) AS ToplamSatisAdedi, SUM(a.ToplamTutar) AS ToplamCiro
    FROM Adisyonlar a
    INNER JOIN Urunler u ON a.UrunID = u.UrunID
    GROUP BY u.UrunAdi, u.Kategori
    ORDER BY ToplamSatisAdedi DESC;
END;
GO

