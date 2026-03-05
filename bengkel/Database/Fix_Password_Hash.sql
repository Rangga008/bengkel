-- ============================================
-- FIX: Update Password Hash untuk User
-- ============================================
-- CATATAN: Script ini tidak akan work karena hash BCrypt
-- harus di-generate via aplikasi C#
--
-- SOLUSI: Jalankan aplikasi dengan parameter --seed-users
-- Command: dotnet run --seed-users
-- ============================================

USE BengkelDB;
GO

-- Hapus semua user yang ada (HATI-HATI!)
TRUNCATE TABLE Users;
GO

PRINT '============================================';
PRINT 'Users table cleared!';
PRINT '';
PRINT 'Langkah selanjutnya:';
PRINT '1. Buka terminal di folder project';
PRINT '2. Jalankan: dotnet run --seed-users';
PRINT '3. Wait hingga selesai';
PRINT '4. Login dengan: admin / admin123';
PRINT '============================================';
GO
