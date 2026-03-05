using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M004_CreateServices : IMigration
    {
        public int Version => 4;
        public string Name => "Create Services Table";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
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
                CREATE INDEX IX_Services_KodeService ON Services(KodeService);
                CREATE INDEX IX_Services_NamaService ON Services(NamaService);
                CREATE INDEX IX_Services_IsActive ON Services(IsActive);";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand("DROP TABLE IF EXISTS Services;", conn, tx).ExecuteNonQuery();
        }
    }
}
