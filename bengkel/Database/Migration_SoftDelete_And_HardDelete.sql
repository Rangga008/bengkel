-- ============================================================
-- Migration: Soft Delete (Karyawan) + Hard Delete (Admin)
-- Tanggal  : 2026-03-02
-- Deskripsi: Mendukung fitur batalkan (soft) oleh karyawan
--            dan hapus permanen (hard) oleh admin.
-- ============================================================

-- ─── 1. Tambah kolom soft-cancel tracking di Penjualan ───────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'Penjualan') AND name = N'CancelledAt')
BEGIN
    ALTER TABLE Penjualan ADD CancelledAt DATETIME NULL;
    PRINT 'Penjualan.CancelledAt ditambahkan.';
END

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'Penjualan') AND name = N'CancelledBy')
BEGIN
    ALTER TABLE Penjualan ADD CancelledBy INT NULL;
    PRINT 'Penjualan.CancelledBy ditambahkan.';
END

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'Penjualan') AND name = N'CancelReason')
BEGIN
    ALTER TABLE Penjualan ADD CancelReason NVARCHAR(500) NULL;
    PRINT 'Penjualan.CancelReason ditambahkan.';
END

-- ─── 2. Tambah kolom soft-cancel tracking di Pembelian ───────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'Pembelian') AND name = N'CancelledAt')
BEGIN
    ALTER TABLE Pembelian ADD CancelledAt DATETIME NULL;
    PRINT 'Pembelian.CancelledAt ditambahkan.';
END

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'Pembelian') AND name = N'CancelledBy')
BEGIN
    ALTER TABLE Pembelian ADD CancelledBy INT NULL;
    PRINT 'Pembelian.CancelledBy ditambahkan.';
END

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'Pembelian') AND name = N'CancelReason')
BEGIN
    ALTER TABLE Pembelian ADD CancelReason NVARCHAR(500) NULL;
    PRINT 'Pembelian.CancelReason ditambahkan.';
END

-- ─── 3. Pastikan Estimasi.IdPenjualan nullable (untuk unlink saat hapus penjualan) ──
IF EXISTS (
    SELECT 1 FROM sys.columns c
    JOIN sys.objects o ON o.object_id = c.object_id
    WHERE o.name = N'Estimasi' AND c.name = N'IdPenjualan'
      AND c.is_nullable = 0)
BEGIN
    -- Hapus FK constraint dulu jika ada
    DECLARE @fkName NVARCHAR(256);
    SELECT @fkName = fk.name
    FROM sys.foreign_keys fk
    JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
    JOIN sys.columns c ON fkc.parent_object_id = c.object_id
        AND fkc.parent_column_id = c.column_id
    WHERE fk.parent_object_id = OBJECT_ID(N'Estimasi')
      AND c.name = 'IdPenjualan';

    IF @fkName IS NOT NULL
    BEGIN
        EXEC('ALTER TABLE Estimasi DROP CONSTRAINT ' + @fkName);
        PRINT 'FK constraint Estimasi.IdPenjualan di-drop.';
    END

    ALTER TABLE Estimasi ALTER COLUMN IdPenjualan INT NULL;
    PRINT 'Estimasi.IdPenjualan diubah menjadi nullable.';

    -- Re-add FK dengan ON DELETE SET NULL
    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE parent_object_id = OBJECT_ID(N'Estimasi')
          AND name = N'FK_Estimasi_Penjualan')
    BEGIN
        ALTER TABLE Estimasi
            ADD CONSTRAINT FK_Estimasi_Penjualan
            FOREIGN KEY (IdPenjualan) REFERENCES Penjualan(IdPenjualan)
            ON DELETE SET NULL;
        PRINT 'FK_Estimasi_Penjualan ditambahkan kembali dengan ON DELETE SET NULL.';
    END
END

-- ─── 4. Index untuk query performa pada status columns ────────────────────────
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'Penjualan') AND name = N'IX_Penjualan_Status')
BEGIN
    CREATE INDEX IX_Penjualan_Status ON Penjualan(StatusPenjualan);
    PRINT 'Index IX_Penjualan_Status dibuat.';
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'Pembelian') AND name = N'IX_Pembelian_Status')
BEGIN
    CREATE INDEX IX_Pembelian_Status ON Pembelian(StatusPembelian);
    PRINT 'Index IX_Pembelian_Status dibuat.';
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'Estimasi') AND name = N'IX_Estimasi_Status')
BEGIN
    CREATE INDEX IX_Estimasi_Status ON Estimasi(StatusEstimasi);
    PRINT 'Index IX_Estimasi_Status dibuat.';
END

PRINT '=== Migration selesai ===';
GO
