using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M002_CreateSuppliers : IMigration
    {
        public int Version => 2;
        public string Name => "Create Suppliers Table";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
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
                CREATE INDEX IX_Suppliers_KodeSupplier ON Suppliers(KodeSupplier);
                CREATE INDEX IX_Suppliers_IsActive ON Suppliers(IsActive);";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand("DROP TABLE IF EXISTS Suppliers;", conn, tx).ExecuteNonQuery();
        }
    }
}
