-- ============================================
-- DATABASE VERIFICATION SCRIPT
-- Check semua table & data
-- ============================================

USE BengkelDB;
GO

PRINT '============================================';
PRINT 'DATABASE VERIFICATION - BengkelDB';
PRINT '============================================';
PRINT '';

-- ============================================
-- CHECK 1: Database Exists
-- ============================================
PRINT '1. Checking Database...';
IF DB_ID('BengkelDB') IS NOT NULL
    PRINT '   ✓ Database BengkelDB exists';
ELSE
BEGIN
    PRINT '   ✗ Database BengkelDB NOT FOUND!';
    PRINT '   Action: Run BengkelDB_Extended_Schema.sql first';
END
PRINT '';

-- ============================================
-- CHECK 2: List All Tables
-- ============================================
PRINT '2. List of Tables:';
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

DECLARE @TableCount INT;
SELECT @TableCount = COUNT(*) 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE';
PRINT '   Total Tables: ' + CAST(@TableCount AS NVARCHAR);
PRINT '';

-- ============================================
-- CHECK 3: NEW TABLES (Extended v2.0)
-- ============================================
PRINT '3. Checking NEW TABLES (v2.0):';

IF OBJECT_ID('Users', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Users WHERE IsDeleted = 0;
    PRINT '   ✓ Users: ' + CAST(@TableCount AS NVARCHAR) + ' records';
END
ELSE
    PRINT '   ✗ Users table NOT FOUND';

IF OBJECT_ID('Suppliers', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Suppliers WHERE IsDeleted = 0;
    PRINT '   ✓ Suppliers: ' + CAST(@TableCount AS NVARCHAR) + ' records (expected: 3)';
END
ELSE
    PRINT '   ✗ Suppliers table NOT FOUND';

IF OBJECT_ID('Spareparts', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Spareparts WHERE IsDeleted = 0;
    PRINT '   ✓ Spareparts: ' + CAST(@TableCount AS NVARCHAR) + ' records (expected: 20)';
END
ELSE
    PRINT '   ✗ Spareparts table NOT FOUND';

IF OBJECT_ID('Services', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Services WHERE IsDeleted = 0;
    PRINT '   ✓ Services: ' + CAST(@TableCount AS NVARCHAR) + ' records (expected: 15)';
END
ELSE
    PRINT '   ✗ Services table NOT FOUND';

IF OBJECT_ID('Pembelian', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Pembelian;
    PRINT '   ✓ Pembelian: ' + CAST(@TableCount AS NVARCHAR) + ' records';
END
ELSE
    PRINT '   ✗ Pembelian table NOT FOUND';

IF OBJECT_ID('Penjualan', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Penjualan;
    PRINT '   ✓ Penjualan: ' + CAST(@TableCount AS NVARCHAR) + ' records';
END
ELSE
    PRINT '   ✗ Penjualan table NOT FOUND';

PRINT '';

-- ============================================
-- CHECK 4: OLD TABLES (Compatibility Layer)
-- ============================================
PRINT '4. Checking OLD TABLES (Compatibility):';

IF OBJECT_ID('Barang', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Barang;
    PRINT '   ✓ Barang: ' + CAST(@TableCount AS NVARCHAR) + ' records (expected: 10)';
END
ELSE
BEGIN
    PRINT '   ✗ Barang table NOT FOUND!';
    PRINT '   Action: Run Compatibility_Layer.sql';
END

IF OBJECT_ID('Transaksi', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM Transaksi;
    PRINT '   ✓ Transaksi: ' + CAST(@TableCount AS NVARCHAR) + ' records';
END
ELSE
BEGIN
    PRINT '   ✗ Transaksi table NOT FOUND!';
    PRINT '   Action: Run Compatibility_Layer.sql';
END

IF OBJECT_ID('BarangMasuk', 'U') IS NOT NULL
BEGIN
    SELECT @TableCount = COUNT(*) FROM BarangMasuk;
    PRINT '   ✓ BarangMasuk: ' + CAST(@TableCount AS NVARCHAR) + ' records';
END
ELSE
BEGIN
    PRINT '   ✗ BarangMasuk table NOT FOUND!';
    PRINT '   Action: Run Compatibility_Layer.sql';
END

PRINT '';

-- ============================================
-- CHECK 5: Column Schema Verification
-- ============================================
PRINT '5. Checking Column Schemas:';

-- Check Users table columns
IF OBJECT_ID('Users', 'U') IS NOT NULL
BEGIN
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IdUser')
        PRINT '   ✓ Users.IdUser exists';
    ELSE
        PRINT '   ✗ Users.IdUser NOT FOUND (Column mismatch!)';
    
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsDeleted')
        PRINT '   ✓ Users.IsDeleted exists';
    ELSE
        PRINT '   ✗ Users.IsDeleted NOT FOUND';
END

-- Check Barang table columns
IF OBJECT_ID('Barang', 'U') IS NOT NULL
BEGIN
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Barang' AND COLUMN_NAME = 'Id')
        PRINT '   ✓ Barang.Id exists';
    ELSE
        PRINT '   ✗ Barang.Id NOT FOUND';
END

PRINT '';

-- ============================================
-- CHECK 6: Sample Data Preview
-- ============================================
PRINT '6. Sample Data Preview:';
PRINT '';

IF OBJECT_ID('Barang', 'U') IS NOT NULL AND EXISTS(SELECT 1 FROM Barang)
BEGIN
    PRINT '   Barang (Top 3):';
    SELECT TOP 3 KodeBarang, NamaBarang, Stok, HargaJual 
    FROM Barang 
    ORDER BY NamaBarang;
END
ELSE
    PRINT '   ✗ No data in Barang table';

PRINT '';

IF OBJECT_ID('Spareparts', 'U') IS NOT NULL AND EXISTS(SELECT 1 FROM Spareparts)
BEGIN
    PRINT '   Spareparts (Top 3):';
    SELECT TOP 3 KodeSparepart, NamaSparepart, Stok, HargaJual 
    FROM Spareparts 
    WHERE IsDeleted = 0
    ORDER BY NamaSparepart;
END
ELSE
    PRINT '   ✗ No data in Spareparts table';

PRINT '';

-- ============================================
-- CHECK 7: Foreign Keys
-- ============================================
PRINT '7. Checking Foreign Keys:';

SELECT 
    fk.name AS FK_Name,
    OBJECT_NAME(fk.parent_object_id) AS Table_Name,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS Column_Name,
    OBJECT_NAME(fk.referenced_object_id) AS Referenced_Table,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS Referenced_Column
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc 
    ON fk.object_id = fkc.constraint_object_id
WHERE OBJECT_NAME(fk.parent_object_id) IN ('Barang', 'Transaksi', 'DetailTransaksi', 'BarangMasuk')
ORDER BY Table_Name;

PRINT '';

-- ============================================
-- CHECK 8: Indexes
-- ============================================
PRINT '8. Checking Indexes on Barang & Transaksi:';

SELECT 
    i.name AS Index_Name,
    t.name AS Table_Name,
    COL_NAME(ic.object_id, ic.column_id) AS Column_Name
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN ('Barang', 'Transaksi', 'Spareparts', 'Penjualan')
    AND i.is_primary_key = 0
ORDER BY t.name, i.name;

PRINT '';

-- ============================================
-- SUMMARY
-- ============================================
PRINT '============================================';
PRINT 'VERIFICATION SUMMARY';
PRINT '============================================';

DECLARE @NewTables INT, @OldTables INT;

SELECT @NewTables = COUNT(*) 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
AND TABLE_NAME IN ('Users', 'Suppliers', 'Spareparts', 'Services', 'Pembelian', 'Penjualan', 'ReturnPembelian', 'ReturnPenjualan', 'Estimasi', 'AuditLog');

SELECT @OldTables = COUNT(*) 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
AND TABLE_NAME IN ('Barang', 'Transaksi', 'DetailTransaksi', 'BarangMasuk');

PRINT 'NEW Tables (v2.0): ' + CAST(@NewTables AS NVARCHAR) + ' / 10 expected';
PRINT 'OLD Tables (compat): ' + CAST(@OldTables AS NVARCHAR) + ' / 4 expected';
PRINT 'Total Tables: ' + CAST((@NewTables + @OldTables) AS NVARCHAR);
PRINT '';

IF @NewTables >= 10 AND @OldTables >= 4
    PRINT 'STATUS: ✓ ALL TABLES READY';
ELSE IF @NewTables >= 10 AND @OldTables < 4
BEGIN
    PRINT 'STATUS: ⚠ NEW TABLES OK, COMPATIBILITY LAYER MISSING';
    PRINT 'ACTION: Run Compatibility_Layer.sql';
END
ELSE
BEGIN
    PRINT 'STATUS: ✗ INCOMPLETE SETUP';
    PRINT 'ACTION: Run BengkelDB_Extended_Schema.sql then Compatibility_Layer.sql';
END

PRINT '============================================';
GO
