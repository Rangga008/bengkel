-- ============================================
-- COMPATIBILITY LAYER - Add Old Tables Back
-- Run this after BengkelDB_Extended_Schema.sql
-- Untuk backward compatibility dengan form lama
-- ============================================

USE BengkelDB;
GO

-- ============================================
-- TABLE: Barang (Old - For Compatibility)
-- ============================================
CREATE TABLE Barang (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    KodeBarang NVARCHAR(50) NOT NULL UNIQUE,
    NamaBarang NVARCHAR(100) NOT NULL,
    HargaBeli DECIMAL(18,2) NOT NULL CHECK (HargaBeli >= 0),
    HargaJual DECIMAL(18,2) NOT NULL CHECK (HargaJual >= HargaBeli),
    Stok INT NOT NULL DEFAULT 0 CHECK (Stok >= 0),
    Satuan NVARCHAR(20) NULL,
    Kategori NVARCHAR(50) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);
GO

CREATE INDEX IX_Barang_KodeBarang ON Barang(KodeBarang);
CREATE INDEX IX_Barang_NamaBarang ON Barang(NamaBarang);
GO

-- ============================================
-- TABLE: Transaksi (Old - For Compatibility)
-- ============================================
CREATE TABLE Transaksi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NoTransaksi NVARCHAR(30) NOT NULL UNIQUE,
    TanggalTransaksi DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL,
    TotalHarga DECIMAL(18,2) NOT NULL,
    TotalProfit DECIMAL(18,2) NOT NULL,
    Keterangan NVARCHAR(255) NULL
);
GO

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

CREATE INDEX IX_Transaksi_NoTransaksi ON Transaksi(NoTransaksi);
CREATE INDEX IX_Transaksi_TanggalTransaksi ON Transaksi(TanggalTransaksi);
GO

-- ============================================
-- TABLE: BarangMasuk (Old - For Compatibility)
-- ============================================
CREATE TABLE BarangMasuk (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BarangId INT NOT NULL FOREIGN KEY REFERENCES Barang(Id),
    NamaBarang NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL CHECK (Jumlah > 0),
    Supplier NVARCHAR(100) NULL,
    TanggalMasuk DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL,
    Keterangan NVARCHAR(255) NULL
);
GO

-- ============================================
-- INSERT Sample Data ke Tabel Barang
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

PRINT '============================================';
PRINT 'Compatibility layer added successfully!';
PRINT 'Tables: Barang, Transaksi, DetailTransaksi, BarangMasuk';
PRINT 'Sample Data: 10 barang';
PRINT '';
PRINT 'Now old forms will work with new database!';
PRINT '============================================';
GO
