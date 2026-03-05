-- ============================================
-- Sistem Manajemen Bengkel - Extended Database Schema
-- Version: 2.0
-- Features: Full bengkel management with purchase, sales, return, estimation
-- ============================================

USE master;
GO

-- Drop existing database if needed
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
-- ENUMS & CONSTANTS
-- ============================================

-- Status Transaksi: Draft, Completed, Cancelled
-- Status Return: Pending, Approved, Rejected
-- Role: Owner, Admin, Kasir

-- ============================================
-- TABLE: Users
-- ============================================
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
GO

-- ============================================
-- TABLE: Suppliers
-- ============================================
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
GO

-- ============================================
-- TABLE: Spareparts
-- ============================================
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
GO

-- ============================================
-- TABLE: Services
-- ============================================
CREATE TABLE Services (
    IdService INT IDENTITY(1,1) PRIMARY KEY,
    KodeService NVARCHAR(20) NOT NULL UNIQUE,
    NamaService NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50) NULL,
    BiayaJasa DECIMAL(18,2) NOT NULL CHECK (BiayaJasa >= 0),
    EstimasiWaktu INT NULL, -- dalam menit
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
GO

-- ============================================
-- TABLE: Pembelian (Purchase)
-- ============================================
CREATE TABLE Pembelian (
    IdPembelian INT IDENTITY(1,1) PRIMARY KEY,
    NoPembelian NVARCHAR(30) NOT NULL UNIQUE, -- Format: PB-YYYYMMDD-XXX
    TanggalPembelian DATETIME NOT NULL DEFAULT GETDATE(),
    IdSupplier INT NOT NULL FOREIGN KEY REFERENCES Suppliers(IdSupplier),
    Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    Diskon DECIMAL(18,2) NULL DEFAULT 0,
    PPN DECIMAL(18,2) NULL DEFAULT 0,
    TotalBiaya DECIMAL(18,2) NOT NULL DEFAULT 0,
    StatusPembelian NVARCHAR(20) NOT NULL DEFAULT 'Completed' CHECK (StatusPembelian IN ('Draft', 'Completed', 'Cancelled')),
    Keterangan NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL,
    CancelledAt DATETIME NULL,
    CancelledBy INT NULL
);
GO

-- ============================================
-- TABLE: DetailPembelian
-- ============================================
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
GO

-- ============================================
-- TABLE: Penjualan (Sales)
-- ============================================
CREATE TABLE Penjualan (
    IdPenjualan INT IDENTITY(1,1) PRIMARY KEY,
    NoPenjualan NVARCHAR(30) NOT NULL UNIQUE, -- Format: PJ-YYYYMMDD-XXX
    TanggalPenjualan DATETIME NOT NULL DEFAULT GETDATE(),
    NamaCustomer NVARCHAR(100) NULL,
    TeleponCustomer NVARCHAR(20) NULL,
    NomorPlat NVARCHAR(20) NULL,
    SubtotalSparepart DECIMAL(18,2) NOT NULL DEFAULT 0,
    SubtotalJasa DECIMAL(18,2) NOT NULL DEFAULT 0,
    Diskon DECIMAL(18,2) NULL DEFAULT 0,
    TotalBiaya DECIMAL(18,2) NOT NULL DEFAULT 0,
    TotalProfit DECIMAL(18,2) NOT NULL DEFAULT 0,
    StatusPenjualan NVARCHAR(20) NOT NULL DEFAULT 'Completed' CHECK (StatusPenjualan IN ('Draft', 'Completed', 'Cancelled')),
    Keterangan NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL,
    CancelledAt DATETIME NULL,
    CancelledBy INT NULL
);
GO

-- ============================================
-- TABLE: DetailPenjualanSparepart
-- ============================================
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
GO

-- ============================================
-- TABLE: DetailPenjualanService
-- ============================================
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
GO

-- ============================================
-- TABLE: ReturnPembelian
-- ============================================
CREATE TABLE ReturnPembelian (
    IdReturnPembelian INT IDENTITY(1,1) PRIMARY KEY,
    NoReturn NVARCHAR(30) NOT NULL UNIQUE, -- Format: RTB-YYYYMMDD-XXX
    TanggalReturn DATETIME NOT NULL DEFAULT GETDATE(),
    IdPembelian INT NOT NULL FOREIGN KEY REFERENCES Pembelian(IdPembelian),
    TotalReturn DECIMAL(18,2) NOT NULL DEFAULT 0,
    StatusReturn NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (StatusReturn IN ('Pending', 'Approved', 'Rejected')),
    Alasan NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    ApprovedAt DATETIME NULL,
    ApprovedBy INT NULL FOREIGN KEY REFERENCES Users(IdUser)
);
GO

-- ============================================
-- TABLE: DetailReturnPembelian
-- ============================================
CREATE TABLE DetailReturnPembelian (
    IdDetailReturnPembelian INT IDENTITY(1,1) PRIMARY KEY,
    IdReturnPembelian INT NOT NULL FOREIGN KEY REFERENCES ReturnPembelian(IdReturnPembelian) ON DELETE CASCADE,
    IdDetailPembelian INT NOT NULL FOREIGN KEY REFERENCES DetailPembelian(IdDetailPembelian),
    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
    NamaSparepart NVARCHAR(100) NOT NULL,
    JumlahReturn INT NOT NULL CHECK (JumlahReturn > 0),
    HargaBeli DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    Alasan NVARCHAR(255) NULL
);
GO

-- ============================================
-- TABLE: ReturnPenjualan
-- ============================================
CREATE TABLE ReturnPenjualan (
    IdReturnPenjualan INT IDENTITY(1,1) PRIMARY KEY,
    NoReturn NVARCHAR(30) NOT NULL UNIQUE, -- Format: RTJ-YYYYMMDD-XXX
    TanggalReturn DATETIME NOT NULL DEFAULT GETDATE(),
    IdPenjualan INT NOT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan),
    TotalReturn DECIMAL(18,2) NOT NULL DEFAULT 0,
    StatusReturn NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (StatusReturn IN ('Pending', 'Approved', 'Rejected')),
    Alasan NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    ApprovedAt DATETIME NULL,
    ApprovedBy INT NULL FOREIGN KEY REFERENCES Users(IdUser)
);
GO

-- ============================================
-- TABLE: DetailReturnPenjualan
-- ============================================
CREATE TABLE DetailReturnPenjualan (
    IdDetailReturnPenjualan INT IDENTITY(1,1) PRIMARY KEY,
    IdReturnPenjualan INT NOT NULL FOREIGN KEY REFERENCES ReturnPenjualan(IdReturnPenjualan) ON DELETE CASCADE,
    IdDetailPenjualanSparepart INT NOT NULL FOREIGN KEY REFERENCES DetailPenjualanSparepart(IdDetailPenjualanSparepart),
    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
    NamaSparepart NVARCHAR(100) NOT NULL,
    JumlahReturn INT NOT NULL CHECK (JumlahReturn > 0),
    HargaJual DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    Alasan NVARCHAR(255) NULL
);
GO

-- ============================================
-- TABLE: Estimasi
-- ============================================
CREATE TABLE Estimasi (
    IdEstimasi INT IDENTITY(1,1) PRIMARY KEY,
    NoEstimasi NVARCHAR(30) NOT NULL UNIQUE, -- Format: EST-YYYYMMDD-XXX
    TanggalEstimasi DATETIME NOT NULL DEFAULT GETDATE(),
    NamaCustomer NVARCHAR(100) NULL,
    TeleponCustomer NVARCHAR(20) NULL,
    NomorPlat NVARCHAR(20) NULL,
    Keluhan NVARCHAR(500) NULL,
    SubtotalSparepart DECIMAL(18,2) NOT NULL DEFAULT 0,
    SubtotalJasa DECIMAL(18,2) NOT NULL DEFAULT 0,
    EstimasiTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    StatusEstimasi NVARCHAR(20) NOT NULL DEFAULT 'Draft' CHECK (StatusEstimasi IN ('Draft', 'Approved', 'Rejected', 'Converted')),
    IdPenjualan INT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan),
    Keterangan NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    UpdatedAt DATETIME NULL,
    UpdatedBy INT NULL
);
GO

-- ============================================
-- TABLE: DetailEstimasiSparepart
-- ============================================
CREATE TABLE DetailEstimasiSparepart (
    IdDetailEstimasiSparepart INT IDENTITY(1,1) PRIMARY KEY,
    IdEstimasi INT NOT NULL FOREIGN KEY REFERENCES Estimasi(IdEstimasi) ON DELETE CASCADE,
    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
    NamaSparepart NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL CHECK (Jumlah > 0),
    HargaJual DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL
);
GO

-- ============================================
-- TABLE: DetailEstimasiService
-- ============================================
CREATE TABLE DetailEstimasiService (
    IdDetailEstimasiService INT IDENTITY(1,1) PRIMARY KEY,
    IdEstimasi INT NOT NULL FOREIGN KEY REFERENCES Estimasi(IdEstimasi) ON DELETE CASCADE,
    IdService INT NOT NULL FOREIGN KEY REFERENCES Services(IdService),
    NamaService NVARCHAR(100) NOT NULL,
    Jumlah INT NOT NULL DEFAULT 1 CHECK (Jumlah > 0),
    BiayaJasa DECIMAL(18,2) NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL
);
GO

-- ============================================
-- TABLE: AuditLog
-- ============================================
CREATE TABLE AuditLog (
    IdAuditLog BIGINT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(50) NOT NULL,
    RecordId INT NOT NULL,
    Action NVARCHAR(20) NOT NULL CHECK (Action IN ('INSERT', 'UPDATE', 'DELETE', 'VIEW')),
    OldValue NVARCHAR(MAX) NULL,
    NewValue NVARCHAR(MAX) NULL,
    UserId INT NULL FOREIGN KEY REFERENCES Users(IdUser),
    Username NVARCHAR(50) NULL,
    IpAddress NVARCHAR(50) NULL,
    UserAgent NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================
-- INDEXES FOR PERFORMANCE
-- ============================================

-- Users
CREATE INDEX IX_Users_Username ON Users(Username);
CREATE INDEX IX_Users_Role ON Users(Role);
CREATE INDEX IX_Users_IsActive ON Users(IsActive);

-- Suppliers
CREATE INDEX IX_Suppliers_KodeSupplier ON Suppliers(KodeSupplier);
CREATE INDEX IX_Suppliers_IsActive ON Suppliers(IsActive);

-- Spareparts
CREATE INDEX IX_Spareparts_KodeSparepart ON Spareparts(KodeSparepart);
CREATE INDEX IX_Spareparts_NamaSparepart ON Spareparts(NamaSparepart);
CREATE INDEX IX_Spareparts_Kategori ON Spareparts(Kategori);
CREATE INDEX IX_Spareparts_Stok ON Spareparts(Stok);
CREATE INDEX IX_Spareparts_IsActive ON Spareparts(IsActive);

-- Services
CREATE INDEX IX_Services_KodeService ON Services(KodeService);
CREATE INDEX IX_Services_NamaService ON Services(NamaService);
CREATE INDEX IX_Services_IsActive ON Services(IsActive);

-- Pembelian
CREATE INDEX IX_Pembelian_NoPembelian ON Pembelian(NoPembelian);
CREATE INDEX IX_Pembelian_TanggalPembelian ON Pembelian(TanggalPembelian);
CREATE INDEX IX_Pembelian_StatusPembelian ON Pembelian(StatusPembelian);

-- Penjualan
CREATE INDEX IX_Penjualan_NoPenjualan ON Penjualan(NoPenjualan);
CREATE INDEX IX_Penjualan_TanggalPenjualan ON Penjualan(TanggalPenjualan);
CREATE INDEX IX_Penjualan_StatusPenjualan ON Penjualan(StatusPenjualan);

-- Return
CREATE INDEX IX_ReturnPembelian_NoReturn ON ReturnPembelian(NoReturn);
CREATE INDEX IX_ReturnPembelian_TanggalReturn ON ReturnPembelian(TanggalReturn);
CREATE INDEX IX_ReturnPenjualan_NoReturn ON ReturnPenjualan(NoReturn);
CREATE INDEX IX_ReturnPenjualan_TanggalReturn ON ReturnPenjualan(TanggalReturn);

-- Estimasi
CREATE INDEX IX_Estimasi_NoEstimasi ON Estimasi(NoEstimasi);
CREATE INDEX IX_Estimasi_TanggalEstimasi ON Estimasi(TanggalEstimasi);
CREATE INDEX IX_Estimasi_StatusEstimasi ON Estimasi(StatusEstimasi);

-- AuditLog
CREATE INDEX IX_AuditLog_TableName ON AuditLog(TableName);
CREATE INDEX IX_AuditLog_RecordId ON AuditLog(RecordId);
CREATE INDEX IX_AuditLog_Action ON AuditLog(Action);
CREATE INDEX IX_AuditLog_UserId ON AuditLog(UserId);
CREATE INDEX IX_AuditLog_CreatedAt ON AuditLog(CreatedAt);
GO

-- ============================================
-- INSERT SAMPLE DATA
-- ============================================

-- Users will be seeded via application (BCrypt hash)

-- Sample Suppliers
INSERT INTO Suppliers (KodeSupplier, NamaSupplier, Alamat, Telepon, ContactPerson)
VALUES 
    ('SUP001', 'PT Sparepart Motor Indonesia', 'Jl. Sudirman No. 123, Jakarta', '021-5551234', 'Budi Santoso'),
    ('SUP002', 'CV Jaya Spare Part', 'Jl. Gatot Subroto No. 456, Bandung', '022-7771234', 'Andi Wijaya'),
    ('SUP003', 'UD Berkah Motor', 'Jl. Ahmad Yani No. 789, Surabaya', '031-8881234', 'Siti Nurhaliza');
GO

-- Sample Spareparts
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
GO

-- Sample Services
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
GO

PRINT '============================================';
PRINT 'Database BengkelDB Extended berhasil dibuat!';
PRINT '============================================';
PRINT '';
PRINT 'Tables Created:';
PRINT '- Users';
PRINT '- Suppliers';
PRINT '- Spareparts (20 sample)';
PRINT '- Services (15 sample)';
PRINT '- Pembelian & DetailPembelian';
PRINT '- Penjualan & Details (Sparepart & Service)';
PRINT '- ReturnPembelian & DetailReturnPembelian';
PRINT '- ReturnPenjualan & DetailReturnPenjualan';
PRINT '- Estimasi & Details';
PRINT '- AuditLog';
PRINT '';
PRINT 'Features:';
PRINT '✓ Soft Delete';
PRINT '✓ Audit Trail';
PRINT '✓ Foreign Keys';
PRINT '✓ Indexes';
PRINT '✓ Check Constraints';
PRINT '';
PRINT 'Next Steps:';
PRINT '1. Run application: dotnet run';
PRINT '2. Dialog akan muncul untuk create users';
PRINT '3. Login dengan admin/admin123';
PRINT '============================================';
GO
