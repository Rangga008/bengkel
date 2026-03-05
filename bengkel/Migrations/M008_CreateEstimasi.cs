using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M008_CreateEstimasi : IMigration
    {
        public int Version => 8;
        public string Name => "Create Estimasi & Detail Tables";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
                CREATE TABLE Estimasi (
                    IdEstimasi INT IDENTITY(1,1) PRIMARY KEY,
                    NoEstimasi NVARCHAR(30) NOT NULL UNIQUE,
                    TanggalEstimasi DATETIME NOT NULL DEFAULT GETDATE(),
                    NamaCustomer NVARCHAR(100) NULL,
                    TeleponCustomer NVARCHAR(20) NULL,
                    NomorPlat NVARCHAR(20) NULL,
                    Keluhan NVARCHAR(500) NULL,
                    SubtotalSparepart DECIMAL(18,2) NOT NULL DEFAULT 0,
                    SubtotalJasa DECIMAL(18,2) NOT NULL DEFAULT 0,
                    EstimasiTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
                    StatusEstimasi NVARCHAR(20) NOT NULL DEFAULT 'Draft'
                        CHECK (StatusEstimasi IN ('Draft','Approved','Rejected','Converted')),
                    IdPenjualan INT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan),
                    Keterangan NVARCHAR(255) NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
                    UpdatedAt DATETIME NULL,
                    UpdatedBy INT NULL
                );
                CREATE INDEX IX_Estimasi_NoEstimasi ON Estimasi(NoEstimasi);
                CREATE INDEX IX_Estimasi_TanggalEstimasi ON Estimasi(TanggalEstimasi);
                CREATE INDEX IX_Estimasi_StatusEstimasi ON Estimasi(StatusEstimasi);

                CREATE TABLE DetailEstimasiSparepart (
                    IdDetailEstimasiSparepart INT IDENTITY(1,1) PRIMARY KEY,
                    IdEstimasi INT NOT NULL FOREIGN KEY REFERENCES Estimasi(IdEstimasi) ON DELETE CASCADE,
                    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
                    NamaSparepart NVARCHAR(100) NOT NULL,
                    Jumlah INT NOT NULL CHECK (Jumlah > 0),
                    HargaJual DECIMAL(18,2) NOT NULL,
                    Subtotal DECIMAL(18,2) NOT NULL
                );

                CREATE TABLE DetailEstimasiService (
                    IdDetailEstimasiService INT IDENTITY(1,1) PRIMARY KEY,
                    IdEstimasi INT NOT NULL FOREIGN KEY REFERENCES Estimasi(IdEstimasi) ON DELETE CASCADE,
                    IdService INT NOT NULL FOREIGN KEY REFERENCES Services(IdService),
                    NamaService NVARCHAR(100) NOT NULL,
                    Jumlah INT NOT NULL DEFAULT 1 CHECK (Jumlah > 0),
                    BiayaJasa DECIMAL(18,2) NOT NULL,
                    Subtotal DECIMAL(18,2) NOT NULL
                );";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand(@"
                DROP TABLE IF EXISTS DetailEstimasiService;
                DROP TABLE IF EXISTS DetailEstimasiSparepart;
                DROP TABLE IF EXISTS Estimasi;", conn, tx).ExecuteNonQuery();
        }
    }
}
