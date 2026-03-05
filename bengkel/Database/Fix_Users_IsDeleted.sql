-- ============================================
-- FIX: Update Existing Users IsDeleted Field
-- Run this if users already exist but dialog keeps appearing
-- ============================================

USE BengkelDB;
GO

PRINT '============================================';
PRINT 'FIXING EXISTING USERS';
PRINT '============================================';
PRINT '';

-- Check if Users table exists
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
BEGIN
    PRINT '✗ Users table not found!';
    PRINT 'Please run Setup_Complete.sql first.';
    RETURN;
END
GO

PRINT 'Checking existing users...';

-- Show current users
SELECT 
    IdUser, 
    Username, 
    Role, 
    IsActive, 
    IsDeleted,
    CASE 
        WHEN IsDeleted IS NULL THEN 'NULL (PROBLEM!)'
        WHEN IsDeleted = 0 THEN 'OK'
        WHEN IsDeleted = 1 THEN 'DELETED'
    END AS IsDeletedStatus
FROM Users;

PRINT '';

-- Count users with NULL IsDeleted
DECLARE @NullCount INT;
SELECT @NullCount = COUNT(*) FROM Users WHERE IsDeleted IS NULL;

IF @NullCount > 0
BEGIN
    PRINT CONCAT('Found ', @NullCount, ' users with NULL IsDeleted - FIXING NOW...');
    
    -- Fix: Set IsDeleted = 0 for users with NULL
    UPDATE Users 
    SET IsDeleted = 0 
    WHERE IsDeleted IS NULL;
    
    PRINT CONCAT('✓ Fixed ', @@ROWCOUNT, ' users');
END
ELSE
BEGIN
    PRINT '✓ All users have valid IsDeleted value';
END

PRINT '';

-- Ensure all active users have IsDeleted = 0
UPDATE Users 
SET IsDeleted = 0 
WHERE IsActive = 1 AND IsDeleted <> 0;

IF @@ROWCOUNT > 0
    PRINT CONCAT('✓ Fixed ', @@ROWCOUNT, ' active users with wrong IsDeleted');

PRINT '';
PRINT '============================================';
PRINT 'VERIFICATION';
PRINT '============================================';

-- Show final status
SELECT 
    IdUser, 
    Username, 
    Role, 
    IsActive, 
    IsDeleted,
    CreatedAt
FROM Users
WHERE IsDeleted = 0
ORDER BY Username;

DECLARE @ActiveUsers INT;
SELECT @ActiveUsers = COUNT(*) FROM Users WHERE IsDeleted = 0;

PRINT '';
PRINT CONCAT('Total Active Users: ', @ActiveUsers);

IF @ActiveUsers >= 3
BEGIN
    PRINT '✓ FIXED! Users are now visible to application';
    PRINT '';
    PRINT 'Expected users:';
    PRINT '  - admin (Admin)';
    PRINT '  - kasir (Kasir)';
    PRINT '  - owner (Owner)';
    PRINT '';
    PRINT 'Next: Run application and login should work without seed dialog!';
END
ELSE
BEGIN
    PRINT '⚠ WARNING: Less than 3 users found';
    PRINT 'You may need to run the application and click "Yes" to seed users';
END

PRINT '============================================';
GO
