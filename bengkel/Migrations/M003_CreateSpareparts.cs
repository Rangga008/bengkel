using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M003_CreateSpareparts : IMigration
    {
        public int Version => 3;
        public string Name => "Create Spareparts Table";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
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
                CREATE INDEX IX_Spareparts_KodeSparepart ON Spareparts(KodeSparepart);
                CREATE INDEX IX_Spareparts_NamaSparepart ON Spareparts(NamaSparepart);
                CREATE INDEX IX_Spareparts_Kategori ON Spareparts(Kategori);
                CREATE INDEX IX_Spareparts_Stok ON Spareparts(Stok);
                CREATE INDEX IX_Spareparts_IsActive ON Spareparts(IsActive);";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand("DROP TABLE IF EXISTS Spareparts;", conn, tx).ExecuteNonQuery();
        }
    }
}
