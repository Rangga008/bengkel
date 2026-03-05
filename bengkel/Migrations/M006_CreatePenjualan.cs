using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M006_CreatePenjualan : IMigration
    {
        public int Version => 6;
        public string Name => "Create Penjualan & Detail Tables";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
                CREATE TABLE Penjualan (
                    IdPenjualan INT IDENTITY(1,1) PRIMARY KEY,
                    NoPenjualan NVARCHAR(30) NOT NULL UNIQUE,
                    TanggalPenjualan DATETIME NOT NULL DEFAULT GETDATE(),
                    NamaCustomer NVARCHAR(100) NULL,
                    TeleponCustomer NVARCHAR(20) NULL,
                    NomorPlat NVARCHAR(20) NULL,
                    SubtotalSparepart DECIMAL(18,2) NOT NULL DEFAULT 0,
                    SubtotalJasa DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Diskon DECIMAL(18,2) NULL DEFAULT 0,
                    TotalBiaya DECIMAL(18,2) NOT NULL DEFAULT 0,
                    TotalProfit DECIMAL(18,2) NOT NULL DEFAULT 0,
                    StatusPenjualan NVARCHAR(20) NOT NULL DEFAULT 'Completed'
                        CHECK (StatusPenjualan IN ('Draft','Completed','Cancelled')),
                    Keterangan NVARCHAR(255) NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
                    UpdatedAt DATETIME NULL,
                    UpdatedBy INT NULL,
                    CancelledAt DATETIME NULL,
                    CancelledBy INT NULL
                );
                CREATE INDEX IX_Penjualan_NoPenjualan ON Penjualan(NoPenjualan);
                CREATE INDEX IX_Penjualan_TanggalPenjualan ON Penjualan(TanggalPenjualan);
                CREATE INDEX IX_Penjualan_StatusPenjualan ON Penjualan(StatusPenjualan);

                CREATE TABLE DetailPenjualanSparepart (
                    IdDetailPenjualanSparepart INT IDENTITY(1,1) PRIMARY KEY,
                    IdPenjualan INT NOT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan) ON DELETE CASCADE,
                    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
                    NamaSparepart NVARCHAR(100) NOT NULL,
                    Jumlah INT NOT NULL CHECK (Jumlah > 0),
                    HargaBeli DECIMAL(18,2) NOT NULL,
                    HargaJual DECIMAL(18,2) NOT NULL,
                    Subtotal DECIMAL(18,2) NOT NULL,
                    Profit DECIMAL(18,2) NOT NULL,
                    Keterangan NVARCHAR(255) NULL
                );

                CREATE TABLE DetailPenjualanService (
                    IdDetailPenjualanService INT IDENTITY(1,1) PRIMARY KEY,
                    IdPenjualan INT NOT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan) ON DELETE CASCADE,
                    IdService INT NOT NULL FOREIGN KEY REFERENCES Services(IdService),
                    NamaService NVARCHAR(100) NOT NULL,
                    Jumlah INT NOT NULL DEFAULT 1 CHECK (Jumlah > 0),
                    BiayaJasa DECIMAL(18,2) NOT NULL,
                    Subtotal DECIMAL(18,2) NOT NULL,
                    NamaMekanik NVARCHAR(100) NULL,
                    Keterangan NVARCHAR(255) NULL
                );";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand(@"
                DROP TABLE IF EXISTS DetailPenjualanService;
                DROP TABLE IF EXISTS DetailPenjualanSparepart;
                DROP TABLE IF EXISTS Penjualan;", conn, tx).ExecuteNonQuery();
        }
    }
}
