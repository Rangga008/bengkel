-- ============================================
-- Sistem Manajemen Bengkel - Database Script
-- SQL Server
-- ============================================

-- Create Database
USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'BengkelDB')
BEGIN
    ALTER DATABASE BengkelDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BengkelDB;
END
GO

CREATE DATABASE BengkelDB;
GO

USE BengkelDB;
GO

-- ============================================
-- Table: Users
-- ============================================
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Kasir', 'Owner')),
    NamaLengkap NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================
-- Table: Barang
-- ============================================
CREATE TABLE Barang (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    KodeBarang NVARCHAR(50) NOT NULL UNIQUE,
    NamaBarang NVARCHAR(100) NOT NULL,
    HargaBeli DECIMAL(18,2) NOT NULL CHECK (HargaBeli > 0),
    HargaJual DECIMAL(18,2) NOT NULL CHECK (HargaJual > 0),
    Stok INT NOT NULL DEFAULT 0 CHECK (Stok >= 0),
    Satuan NVARCHAR(20) NULL,
    Kategori NVARCHAR(50) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);
GO

-- ============================================
-- Table: Transaksi
-- ============================================
CREATE TABLE Transaksi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NoTransaksi NVARCHAR(50) NOT NULL UNIQUE,
    TanggalTransaksi DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
    TotalHarga DECIMAL(18,2) NOT NULL,
    TotalProfit DECIMAL(18,2) NOT NULL,
    Keterangan NVARCHAR(255) NULL
);
GO

-- ============================================
-- Table: DetailTransaksi
-- ============================================
CREATE TABLE DetailTransaksi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TransaksiId INT NOT NULL FOREIGN KEY REFERENCES Transaksi(Id) ON DELETE CASCADE,
    BarangId INT NOT NULL FOREIGN KEY REFERENCES Barang(Id),
    NamaBarang NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL CHECK (Jumlah > 0),
    HargaBeli DECIMAL(18,2) NOT NULL,
    HargaJual DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    Profit DECIMAL(18,2) NOT NULL
);
GO

-- ============================================
-- Table: BarangMasuk
-- ============================================
CREATE TABLE BarangMasuk (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BarangId INT NOT NULL FOREIGN KEY REFERENCES Barang(Id),
    NamaBarang NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL CHECK (Jumlah > 0),
    Supplier NVARCHAR(100) NULL,
    TanggalMasuk DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
    Keterangan NVARCHAR(255) NULL
);
GO

-- ============================================
-- Insert Default Users
-- Password untuk semua user: admin123
-- CATATAN: Users akan dibuat otomatis saat pertama kali run aplikasi
-- Atau jalankan manual: dotnet run --seed-users
-- ============================================
-- Tidak ada INSERT di sini, users akan di-seed via aplikasi
-- untuk memastikan BCrypt hash yang benar

-- ============================================
-- Insert Sample Barang
-- ============================================
INSERT INTO Barang (KodeBarang, NamaBarang, HargaBeli, HargaJual, Stok, Satuan, Kategori)
VALUES 
    ('BRG001', 'Oli Mesin 1 Liter', 35000, 50000, 50, 'Botol', 'Oli'),
    ('BRG002', 'Ban Motor', 150000, 200000, 20, 'Pcs', 'Ban'),
    ('BRG003', 'Aki Motor', 200000, 280000, 15, 'Pcs', 'Aki'),
    ('BRG004', 'Kampas Rem', 45000, 65000, 30, 'Set', 'Rem'),
    ('BRG005', 'Filter Oli', 15000, 25000, 100, 'Pcs', 'Filter'),
    ('BRG006', 'Busi', 12000, 20000, 80, 'Pcs', 'Kelistrikan'),
    ('BRG007', 'Rantai Motor', 80000, 120000, 25, 'Pcs', 'Transmisi'),
    ('BRG008', 'Kabel Gas', 25000, 40000, 40, 'Pcs', 'Kabel'),
    ('BRG009', 'Lampu Depan', 65000, 95000, 20, 'Pcs', 'Lampu'),
    ('BRG010', 'Spion', 35000, 55000, 30, 'Pcs', 'Aksesoris');
GO

-- ============================================
-- Create Indexes for Performance
-- ============================================
CREATE INDEX IX_Barang_NamaBarang ON Barang(NamaBarang);
CREATE INDEX IX_Barang_KodeBarang ON Barang(KodeBarang);
CREATE INDEX IX_Transaksi_TanggalTransaksi ON Transaksi(TanggalTransaksi);
CREATE INDEX IX_Transaksi_NoTransaksi ON Transaksi(NoTransaksi);
CREATE INDEX IX_DetailTransaksi_TransaksiId ON DetailTransaksi(TransaksiId);
CREATE INDEX IX_BarangMasuk_TanggalMasuk ON BarangMasuk(TanggalMasuk);
GO

-- ============================================
-- Create Views for Reporting
-- ============================================

-- View: Laporan Stok Barang
CREATE VIEW vw_StokBarang AS
SELECT 
    b.Id,
    b.KodeBarang,
    b.NamaBarang,
    b.HargaBeli,
    b.HargaJual,
    b.Stok,
    b.Satuan,
    b.Kategori,
    (b.Stok * b.HargaBeli) AS NilaiStok,
    CASE 
        WHEN b.Stok = 0 THEN 'Habis'
        WHEN b.Stok < 10 THEN 'Menipis'
        ELSE 'Aman'
    END AS StatusStok
FROM Barang b;
GO

-- View: Laporan Transaksi Harian
CREATE VIEW vw_TransaksiHarian AS
SELECT 
    CAST(t.TanggalTransaksi AS DATE) AS Tanggal,
    COUNT(t.Id) AS JumlahTransaksi,
    SUM(t.TotalHarga) AS TotalPenjualan,
    SUM(t.TotalProfit) AS TotalProfit
FROM Transaksi t
GROUP BY CAST(t.TanggalTransaksi AS DATE);
GO

-- ============================================
-- Create Stored Procedures
-- ============================================

-- SP: Get Laporan Penjualan by Date Range
CREATE PROCEDURE sp_GetLaporanPenjualan
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.NoTransaksi,
        t.TanggalTransaksi,
        u.NamaLengkap AS Kasir,
        t.TotalHarga,
        t.TotalProfit
    FROM Transaksi t
    INNER JOIN Users u ON t.UserId = u.Id
    WHERE CAST(t.TanggalTransaksi AS DATE) BETWEEN @StartDate AND @EndDate
    ORDER BY t.TanggalTransaksi DESC;
END
GO

-- SP: Get Barang Terlaris
CREATE PROCEDURE sp_GetBarangTerlaris
    @TopN INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@TopN)
        b.KodeBarang,
        b.NamaBarang,
        SUM(dt.Jumlah) AS TotalTerjual,
        SUM(dt.Subtotal) AS TotalPenjualan,
        SUM(dt.Profit) AS TotalProfit
    FROM DetailTransaksi dt
    INNER JOIN Barang b ON dt.BarangId = b.Id
    GROUP BY b.KodeBarang, b.NamaBarang
    ORDER BY SUM(dt.Jumlah) DESC;
END
GO

-- ============================================
-- Display Success Message
-- ============================================
PRINT '==============================================';
PRINT 'Database BengkelDB berhasil dibuat!';
PRINT '==============================================';
PRINT '';
PRINT 'Default Users:';
PRINT '- Username: admin | Password: admin123 | Role: Admin';
PRINT '- Username: kasir | Password: admin123 | Role: Kasir';
PRINT '- Username: owner | Password: admin123 | Role: Owner';
PRINT '';
PRINT '10 sample barang telah ditambahkan';
PRINT '==============================================';
GO
