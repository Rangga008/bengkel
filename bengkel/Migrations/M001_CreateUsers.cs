using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M001_CreateUsers : IMigration
    {
        public int Version => 1;
        public string Name => "Create Users Table";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
                CREATE TABLE Users (
                    IdUser INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(50) NOT NULL UNIQUE,
                    PasswordHash NVARCHAR(255) NOT NULL,
                    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Owner','Admin','Kasir')),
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
                CREATE INDEX IX_Users_Username ON Users(Username);
                CREATE INDEX IX_Users_Role ON Users(Role);
                CREATE INDEX IX_Users_IsActive ON Users(IsActive);";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand("DROP TABLE IF EXISTS Users;", conn, tx).ExecuteNonQuery();
        }
    }
}
