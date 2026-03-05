using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M005_CreatePembelian : IMigration
    {
        public int Version => 5;
        public string Name => "Create Pembelian & DetailPembelian Tables";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
                CREATE TABLE Pembelian (
                    IdPembelian INT IDENTITY(1,1) PRIMARY KEY,
                    NoPembelian NVARCHAR(30) NOT NULL UNIQUE,
                    TanggalPembelian DATETIME NOT NULL DEFAULT GETDATE(),
                    IdSupplier INT NOT NULL FOREIGN KEY REFERENCES Suppliers(IdSupplier),
                    Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Diskon DECIMAL(18,2) NULL DEFAULT 0,
                    PPN DECIMAL(18,2) NULL DEFAULT 0,
                    TotalBiaya DECIMAL(18,2) NOT NULL DEFAULT 0,
                    StatusPembelian NVARCHAR(20) NOT NULL DEFAULT 'Completed'
                        CHECK (StatusPembelian IN ('Draft','Completed','Cancelled')),
                    Keterangan NVARCHAR(255) NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
                    UpdatedAt DATETIME NULL,
                    UpdatedBy INT NULL,
                    CancelledAt DATETIME NULL,
                    CancelledBy INT NULL
                );
                CREATE INDEX IX_Pembelian_NoPembelian ON Pembelian(NoPembelian);
                CREATE INDEX IX_Pembelian_TanggalPembelian ON Pembelian(TanggalPembelian);
                CREATE INDEX IX_Pembelian_StatusPembelian ON Pembelian(StatusPembelian);

                CREATE TABLE DetailPembelian (
                    IdDetailPembelian INT IDENTITY(1,1) PRIMARY KEY,
                    IdPembelian INT NOT NULL FOREIGN KEY REFERENCES Pembelian(IdPembelian) ON DELETE CASCADE,
                    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
                    NamaSparepart NVARCHAR(100) NOT NULL,
                    Jumlah INT NOT NULL CHECK (Jumlah > 0),
                    HargaBeli DECIMAL(18,2) NOT NULL,
                    Subtotal DECIMAL(18,2) NOT NULL,
                    Keterangan NVARCHAR(255) NULL
                );";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand(@"
                DROP TABLE IF EXISTS DetailPembelian;
                DROP TABLE IF EXISTS Pembelian;", conn, tx).ExecuteNonQuery();
        }
    }
}
