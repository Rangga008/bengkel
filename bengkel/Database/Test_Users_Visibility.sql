-- ============================================
-- QUICK TEST: Verify Users Are Visible
-- Run this to test if fix worked
-- ============================================

USE BengkelDB;
GO

PRINT '============================================';
PRINT 'USERS VISIBILITY TEST';
PRINT '============================================';
PRINT '';

-- Test 1: Check table exists
PRINT 'TEST 1: Checking Users table...';
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
    PRINT '  ✓ Users table exists';
ELSE
BEGIN
    PRINT '  ✗ Users table NOT FOUND!';
    PRINT '  Action: Run Setup_Complete.sql';
    RETURN;
END
PRINT '';

-- Test 2: Check column schema
PRINT 'TEST 2: Checking IsDeleted column...';
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsDeleted')
    PRINT '  ✓ IsDeleted column exists';
ELSE
BEGIN
    PRINT '  ✗ IsDeleted column NOT FOUND!';
    PRINT '  Action: Run Setup_Complete.sql to recreate table';
    RETURN;
END
PRINT '';

-- Test 3: Count total users
PRINT 'TEST 3: Counting users...';
DECLARE @TotalUsers INT;
SELECT @TotalUsers = COUNT(*) FROM Users;
PRINT CONCAT('  Total users in table: ', @TotalUsers);

IF @TotalUsers = 0
BEGIN
    PRINT '  ⚠ WARNING: No users found!';
    PRINT '  Action: Run application and click Yes to seed users';
END
PRINT '';

-- Test 4: Count active users (IsDeleted = 0)
PRINT 'TEST 4: Counting active users (IsDeleted = 0)...';
DECLARE @ActiveUsers INT;
SELECT @ActiveUsers = COUNT(*) FROM Users WHERE IsDeleted = 0;
PRINT CONCAT('  Active users: ', @ActiveUsers);

IF @ActiveUsers = 0 AND @TotalUsers > 0
BEGIN
    PRINT '  ✗ PROBLEM: Users exist but all have IsDeleted = 1 or NULL!';
    PRINT '  Action: Run Fix_Users_IsDeleted.sql';
END
ELSE IF @ActiveUsers >= 3
BEGIN
    PRINT '  ✓ GOOD: At least 3 active users found';
END
PRINT '';

-- Test 5: Check for NULL IsDeleted
PRINT 'TEST 5: Checking for NULL IsDeleted...';
DECLARE @NullCount INT;
SELECT @NullCount = COUNT(*) FROM Users WHERE IsDeleted IS NULL;

IF @NullCount > 0
BEGIN
    PRINT CONCAT('  ✗ PROBLEM: ', @NullCount, ' users have NULL IsDeleted!');
    PRINT '  Action: Run Fix_Users_IsDeleted.sql';
END
ELSE
    PRINT '  ✓ OK: No users with NULL IsDeleted';
PRINT '';

-- Test 6: List all active users
PRINT 'TEST 6: Listing active users...';
IF EXISTS (SELECT * FROM Users WHERE IsDeleted = 0)
BEGIN
    SELECT 
        Username, 
        Role, 
        NamaLengkap,
        IsActive,
        IsDeleted,
        CASE 
            WHEN IsDeleted = 0 THEN '✓ VISIBLE'
            WHEN IsDeleted = 1 THEN '✗ DELETED'
            WHEN IsDeleted IS NULL THEN '✗ NULL'
        END AS Status
    FROM Users
    WHERE IsDeleted = 0
    ORDER BY Username;
END
ELSE
    PRINT '  ✗ No active users to display';
PRINT '';

-- Test 7: Simulate GetAll() query
PRINT 'TEST 7: Simulating UserRepository.GetAll()...';
DECLARE @GetAllCount INT;
SELECT @GetAllCount = COUNT(*) 
FROM Users 
WHERE IsDeleted = 0;

PRINT CONCAT('  Query result: ', @GetAllCount, ' users');
PRINT '  (This is what application will see)';
PRINT '';

-- FINAL VERDICT
PRINT '============================================';
PRINT 'FINAL VERDICT';
PRINT '============================================';

IF @ActiveUsers >= 3 AND @NullCount = 0
BEGIN
    PRINT '✓✓✓ ALL TESTS PASSED! ✓✓✓';
    PRINT '';
    PRINT 'Users are properly configured.';
    PRINT 'Application should work without showing seed dialog.';
    PRINT '';
    PRINT 'Expected behavior:';
    PRINT '  1. Run application';
    PRINT '  2. LoginForm appears';
    PRINT '  3. NO seed dialog';
    PRINT '  4. Can login directly';
END
ELSE IF @ActiveUsers = 0 AND @TotalUsers = 0
BEGIN
    PRINT '⚠ NO USERS FOUND';
    PRINT '';
    PRINT 'This is expected for fresh database.';
    PRINT '';
    PRINT 'Next steps:';
    PRINT '  1. Run application';
    PRINT '  2. Dialog will appear (first time only)';
    PRINT '  3. Click "Yes" to seed users';
    PRINT '  4. After that, no more dialogs';
END
ELSE
BEGIN
    PRINT '✗✗✗ PROBLEMS DETECTED! ✗✗✗';
    PRINT '';
    PRINT 'Issues found:';
    IF @ActiveUsers = 0 AND @TotalUsers > 0
        PRINT '  - Users exist but not visible (IsDeleted problem)';
    IF @NullCount > 0
        PRINT '  - Some users have NULL IsDeleted';
    PRINT '';
    PRINT 'ACTION REQUIRED:';
    PRINT '  Execute: Fix_Users_IsDeleted.sql';
    PRINT '';
    PRINT 'Then run this test again.';
END

PRINT '============================================';
GO
