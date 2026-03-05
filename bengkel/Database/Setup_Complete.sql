-- ============================================
-- COMPLETE DATABASE SETUP
-- All-in-One Script: Extended + Compatibility
-- Run this ONCE to setup complete database
-- ============================================

PRINT '============================================';
PRINT 'BENGKEL DATABASE SETUP - STARTING';
PRINT '============================================';
PRINT '';

USE master;
GO

-- ============================================
-- STEP 1: Drop & Create Database
-- ============================================
PRINT 'STEP 1: Creating Database...';

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'BengkelDB')
BEGIN
    ALTER DATABASE BengkelDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BengkelDB;
    PRINT '   ✓ Old database dropped';
END

CREATE DATABASE BengkelDB;
PRINT '   ✓ Database BengkelDB created';
GO

USE BengkelDB;
GO

-- ============================================
-- STEP 2: Create NEW TABLES (v2.0 Extended)
-- ============================================
PRINT '';
PRINT 'STEP 2: Creating NEW TABLES (v2.0)...';

-- Users
CREATE TABLE Users (
    IdUser INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Owner', 'Admin', 'Kasir')),
    NamaLengkap NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NULL,
    Telepon NVARCHAR(20) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL,
    DeletedAt DATETIME NULL,
    DeletedBy INT NULL
);
PRINT '   ✓ Users created';

-- Suppliers
CREATE TABLE Suppliers (
    IdSupplier INT IDENTITY(1,1) PRIMARY KEY,
    KodeSupplier NVARCHAR(20) NOT NULL UNIQUE,
    NamaSupplier NVARCHAR(100) NOT NULL,
    Alamat NVARCHAR(255) NULL,
    Telepon NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    ContactPerson NVARCHAR(100) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL,
    DeletedAt DATETIME NULL,
    DeletedBy INT NULL
);
PRINT '   ✓ Suppliers created';

-- Spareparts
CREATE TABLE Spareparts (
    IdSparepart INT IDENTITY(1,1) PRIMARY KEY,
    KodeSparepart NVARCHAR(50) NOT NULL UNIQUE,
    NamaSparepart NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NULL,
    HargaBeli DECIMAL(18,2) NOT NULL CHECK (HargaBeli >= 0),
    HargaJual DECIMAL(18,2) NOT NULL CHECK (HargaJual >= 0),
    Stok INT NOT NULL DEFAULT 0 CHECK (Stok >= 0),
    MinimumStok INT NOT NULL DEFAULT 5,
    Satuan NVARCHAR(20) NULL,
    Lokasi NVARCHAR(50) NULL,
    Keterangan NVARCHAR(255) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL,
    DeletedAt DATETIME NULL,
    DeletedBy INT NULL
);
PRINT '   ✓ Spareparts created';

-- Services
CREATE TABLE Services (
    IdService INT IDENTITY(1,1) PRIMARY KEY,
    KodeService NVARCHAR(20) NOT NULL UNIQUE,
    NamaService NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NULL,
    BiayaJasa DECIMAL(18,2) NOT NULL CHECK (BiayaJasa >= 0),
    EstimasiWaktu INT NULL,
    Keterangan NVARCHAR(255) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL,
    DeletedAt DATETIME NULL,
    DeletedBy INT NULL
);
PRINT '   ✓ Services created';

-- Pembelian
CREATE TABLE Pembelian (
    IdPembelian INT IDENTITY(1,1) PRIMARY KEY,
    NoPembelian NVARCHAR(30) NOT NULL UNIQUE,
    TanggalPembelian DATETIME NOT NULL DEFAULT GETDATE(),
    IdSupplier INT NOT NULL FOREIGN KEY REFERENCES Suppliers(IdSupplier),
    Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    Diskon DECIMAL(18,2) NULL DEFAULT 0,
    PPN DECIMAL(18,2) NULL DEFAULT 0,
    TotalBiaya DECIMAL(18,2) NOT NULL DEFAULT 0,
    StatusPembelian NVARCHAR(20) NOT NULL DEFAULT 'Completed',
    Keterangan NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL
);
PRINT '   ✓ Pembelian created';

-- DetailPembelian
CREATE TABLE DetailPembelian (
    IdDetailPembelian INT IDENTITY(1,1) PRIMARY KEY,
    IdPembelian INT NOT NULL FOREIGN KEY REFERENCES Pembelian(IdPembelian) ON DELETE CASCADE,
    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
    NamaSparepart NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL CHECK (Jumlah > 0),
    HargaBeli DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    Keterangan NVARCHAR(255) NULL
);
PRINT '   ✓ DetailPembelian created';

-- Penjualan
CREATE TABLE Penjualan (
    IdPenjualan INT IDENTITY(1,1) PRIMARY KEY,
    NoPenjualan NVARCHAR(30) NOT NULL UNIQUE,
    TanggalPenjualan DATETIME NOT NULL DEFAULT GETDATE(),
    NamaCustomer NVARCHAR(100) NULL,
    TeleponCustomer NVARCHAR(20) NULL,
    NomorPlat NVARCHAR(20) NULL,
    SubtotalSparepart DECIMAL(18,2) NOT NULL DEFAULT 0,
    SubtotalJasa DECIMAL(18,2) NOT NULL DEFAULT 0,
    Diskon DECIMAL(18,2) NULL DEFAULT 0,
    TotalBiaya DECIMAL(18,2) NOT NULL DEFAULT 0,
    TotalProfit DECIMAL(18,2) NOT NULL DEFAULT 0,
    StatusPenjualan NVARCHAR(20) NOT NULL DEFAULT 'Completed',
    Keterangan NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL
);
PRINT '   ✓ Penjualan created';

-- DetailPenjualanSparepart
CREATE TABLE DetailPenjualanSparepart (
    IdDetailPenjualanSparepart INT IDENTITY(1,1) PRIMARY KEY,
    IdPenjualan INT NOT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan) ON DELETE CASCADE,
    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
    NamaSparepart NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL CHECK (Jumlah > 0),
    HargaBeli DECIMAL(18,2) NOT NULL,
    HargaJual DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    Profit DECIMAL(18,2) NOT NULL,
    Keterangan NVARCHAR(255) NULL
);
PRINT '   ✓ DetailPenjualanSparepart created';

-- DetailPenjualanService
CREATE TABLE DetailPenjualanService (
    IdDetailPenjualanService INT IDENTITY(1,1) PRIMARY KEY,
    IdPenjualan INT NOT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan) ON DELETE CASCADE,
    IdService INT NOT NULL FOREIGN KEY REFERENCES Services(IdService),
    NamaService NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL DEFAULT 1 CHECK (Jumlah > 0),
    BiayaJasa DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    NamaMekanik NVARCHAR(100) NULL,
    Keterangan NVARCHAR(255) NULL
);
PRINT '   ✓ DetailPenjualanService created';

-- AuditLog
CREATE TABLE AuditLog (
    IdAuditLog BIGINT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(50) NOT NULL,
    RecordId INT NOT NULL,
    Action NVARCHAR(20) NOT NULL,
    OldValue NVARCHAR(MAX) NULL,
    NewValue NVARCHAR(MAX) NULL,
    UserId INT NULL FOREIGN KEY REFERENCES Users(IdUser),
    Username NVARCHAR(50) NULL,
    IpAddress NVARCHAR(50) NULL,
    UserAgent NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
PRINT '   ✓ AuditLog created';

-- ============================================
-- STEP 3: Create OLD TABLES (Compatibility)
-- ============================================
PRINT '';
PRINT 'STEP 3: Creating OLD TABLES (Compatibility)...';

-- Barang (Old)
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
PRINT '   ✓ Barang created';

-- Transaksi (Old)
CREATE TABLE Transaksi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NoTransaksi NVARCHAR(30) NOT NULL UNIQUE,
    TanggalTransaksi DATETIME NOT NULL DEFAULT GETDATE(),
    UserId INT NOT NULL,
    TotalHarga DECIMAL(18,2) NOT NULL,
    TotalProfit DECIMAL(18,2) NOT NULL,
    Keterangan NVARCHAR(255) NULL
);
PRINT '   ✓ Transaksi created';

-- DetailTransaksi (Old)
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
PRINT '   ✓ DetailTransaksi created';

-- BarangMasuk (Old)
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
PRINT '   ✓ BarangMasuk created';

-- ============================================
-- STEP 4: Create Indexes
-- ============================================
PRINT '';
PRINT 'STEP 4: Creating Indexes...';

-- New tables indexes
CREATE INDEX IX_Users_Username ON Users(Username);
CREATE INDEX IX_Suppliers_KodeSupplier ON Suppliers(KodeSupplier);
CREATE INDEX IX_Spareparts_KodeSparepart ON Spareparts(KodeSparepart);
CREATE INDEX IX_Spareparts_Stok ON Spareparts(Stok);
CREATE INDEX IX_Services_KodeService ON Services(KodeService);
CREATE INDEX IX_Pembelian_NoPembelian ON Pembelian(NoPembelian);
CREATE INDEX IX_Penjualan_NoPenjualan ON Penjualan(NoPenjualan);

-- Old tables indexes
CREATE INDEX IX_Barang_KodeBarang ON Barang(KodeBarang);
CREATE INDEX IX_Transaksi_NoTransaksi ON Transaksi(NoTransaksi);

PRINT '   ✓ All indexes created';

-- ============================================
-- STEP 5: Insert Sample Data - Suppliers
-- ============================================
PRINT '';
PRINT 'STEP 5: Inserting Sample Data...';

INSERT INTO Suppliers (KodeSupplier, NamaSupplier, Alamat, Telepon, ContactPerson)
VALUES 
    ('SUP001', 'PT Sparepart Motor Indonesia', 'Jl. Sudirman No. 123, Jakarta', '021-5551234', 'Budi Santoso'),
    ('SUP002', 'CV Jaya Spare Part', 'Jl. Gatot Subroto No. 456, Bandung', '022-7771234', 'Andi Wijaya'),
    ('SUP003', 'UD Berkah Motor', 'Jl. Ahmad Yani No. 789, Surabaya', '031-8881234', 'Siti Nurhaliza');
PRINT '   ✓ Suppliers: 3 records';

-- ============================================
-- STEP 6: Insert Sample Data - Spareparts
-- ============================================
INSERT INTO Spareparts (KodeSparepart, NamaSparepart, Kategori, HargaBeli, HargaJual, Stok, MinimumStok, Satuan, Lokasi)
VALUES 
    ('SP001', 'Oli Mesin SAE 10W-40 1L', 'Oli & Pelumas', 35000, 50000, 50, 10, 'Botol', 'Rak A1'),
    ('SP002', 'Ban Luar 80/90-14', 'Ban & Velg', 120000, 180000, 20, 5, 'Pcs', 'Rak B1'),
    ('SP003', 'Ban Dalam 80/90-14', 'Ban & Velg', 25000, 40000, 30, 10, 'Pcs', 'Rak B1'),
    ('SP004', 'Aki Motor 12V 5Ah', 'Kelistrikan', 180000, 250000, 15, 5, 'Pcs', 'Rak C1'),
    ('SP005', 'Kampas Rem Depan', 'Rem', 45000, 75000, 25, 8, 'Set', 'Rak D1'),
    ('SP006', 'Kampas Rem Belakang', 'Rem', 40000, 70000, 25, 8, 'Set', 'Rak D1'),
    ('SP007', 'Filter Oli', 'Filter', 15000, 25000, 100, 20, 'Pcs', 'Rak E1'),
    ('SP008', 'Filter Udara', 'Filter', 35000, 55000, 50, 15, 'Pcs', 'Rak E1'),
    ('SP009', 'Busi NGK Iridium', 'Kelistrikan', 45000, 70000, 60, 15, 'Pcs', 'Rak C2'),
    ('SP010', 'Rantai Motor 428H', 'Transmisi', 85000, 130000, 20, 5, 'Pcs', 'Rak F1'),
    ('SP011', 'Gear Depan 14T', 'Transmisi', 45000, 75000, 30, 10, 'Pcs', 'Rak F2'),
    ('SP012', 'Gear Belakang 40T', 'Transmisi', 65000, 100000, 25, 8, 'Pcs', 'Rak F2'),
    ('SP013', 'Kabel Gas', 'Kabel', 25000, 45000, 40, 10, 'Pcs', 'Rak G1'),
    ('SP014', 'Kabel Rem Depan', 'Kabel', 20000, 35000, 40, 10, 'Pcs', 'Rak G1'),
    ('SP015', 'Lampu Depan LED', 'Kelistrikan', 150000, 220000, 15, 5, 'Pcs', 'Rak C3'),
    ('SP016', 'Lampu Belakang LED', 'Kelistrikan', 80000, 120000, 20, 5, 'Pcs', 'Rak C3'),
    ('SP017', 'Spion Kanan', 'Body & Aksesoris', 35000, 60000, 30, 10, 'Pcs', 'Rak H1'),
    ('SP018', 'Spion Kiri', 'Body & Aksesoris', 35000, 60000, 30, 10, 'Pcs', 'Rak H1'),
    ('SP019', 'CVT Belt', 'Transmisi', 120000, 180000, 15, 5, 'Pcs', 'Rak F3'),
    ('SP020', 'Roller CVT', 'Transmisi', 85000, 130000, 25, 8, 'Set', 'Rak F3');
PRINT '   ✓ Spareparts: 20 records';

-- ============================================
-- STEP 7: Insert Sample Data - Services
-- ============================================
INSERT INTO Services (KodeService, NamaService, Kategori, BiayaJasa, EstimasiWaktu)
VALUES 
    ('SRV001', 'Ganti Oli + Filter', 'Servis Rutin', 25000, 15),
    ('SRV002', 'Tune Up Motor', 'Servis Rutin', 75000, 45),
    ('SRV003', 'Ganti Ban', 'Ban', 15000, 20),
    ('SRV004', 'Tambal Ban', 'Ban', 10000, 15),
    ('SRV005', 'Service Rem', 'Rem', 50000, 30),
    ('SRV006', 'Ganti Kampas Rem', 'Rem', 35000, 25),
    ('SRV007', 'Service CVT', 'Transmisi', 100000, 60),
    ('SRV008', 'Ganti Rantai & Gear', 'Transmisi', 50000, 40),
    ('SRV009', 'Cuci Motor', 'Perawatan', 15000, 20),
    ('SRV010', 'Cuci Motor + Salon', 'Perawatan', 50000, 60),
    ('SRV011', 'Ganti Aki', 'Kelistrikan', 20000, 15),
    ('SRV012', 'Service Kelistrikan', 'Kelistrikan', 75000, 45),
    ('SRV013', 'Ganti Lampu', 'Kelistrikan', 15000, 10),
    ('SRV014', 'Spooring Roda', 'Roda', 35000, 30),
    ('SRV015', 'Balancing Roda', 'Roda', 25000, 20);
PRINT '   ✓ Services: 15 records';

-- ============================================
-- STEP 8: Insert Sample Data - Barang (Old)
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
PRINT '   ✓ Barang: 10 records';

-- ============================================
-- FINAL SUMMARY
-- ============================================
PRINT '';
PRINT '============================================';
PRINT 'DATABASE SETUP COMPLETED SUCCESSFULLY!';
PRINT '============================================';
PRINT '';
PRINT 'Summary:';
PRINT '  ✓ Database: BengkelDB';
PRINT '  ✓ NEW Tables: 11 (Users, Suppliers, Spareparts, etc.)';
PRINT '  ✓ OLD Tables: 4 (Barang, Transaksi, etc.)';
PRINT '  ✓ Total Tables: 15';
PRINT '  ✓ Sample Data: Loaded';
PRINT '  ✓ Indexes: Created';
PRINT '';
PRINT 'Data Loaded:';
PRINT '  - Suppliers: 3 records';
PRINT '  - Spareparts: 20 records';
PRINT '  - Services: 15 records';
PRINT '  - Barang: 10 records';
PRINT '';
PRINT 'Next Steps:';
PRINT '  1. Run application: dotnet run';
PRINT '  2. Create users (dialog will appear)';
PRINT '  3. Login: admin / admin123';
PRINT '  4. Test all features!';
PRINT '';
PRINT '============================================';
PRINT 'READY TO USE! ✓';
PRINT '============================================';
GO
