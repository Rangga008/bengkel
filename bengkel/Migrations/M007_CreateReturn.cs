using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M007_CreateReturn : IMigration
    {
        public int Version => 7;
        public string Name => "Create ReturnPembelian & ReturnPenjualan Tables";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
                CREATE TABLE ReturnPembelian (
                    IdReturnPembelian INT IDENTITY(1,1) PRIMARY KEY,
                    NoReturn NVARCHAR(30) NOT NULL UNIQUE,
                    TanggalReturn DATETIME NOT NULL DEFAULT GETDATE(),
                    IdPembelian INT NOT NULL FOREIGN KEY REFERENCES Pembelian(IdPembelian),
                    TotalReturn DECIMAL(18,2) NOT NULL DEFAULT 0,
                    StatusReturn NVARCHAR(20) NOT NULL DEFAULT 'Pending'
                        CHECK (StatusReturn IN ('Pending','Approved','Rejected')),
                    Alasan NVARCHAR(255) NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
                    ApprovedAt DATETIME NULL,
                    ApprovedBy INT NULL FOREIGN KEY REFERENCES Users(IdUser)
                );
                CREATE INDEX IX_ReturnPembelian_NoReturn ON ReturnPembelian(NoReturn);
                CREATE INDEX IX_ReturnPembelian_TanggalReturn ON ReturnPembelian(TanggalReturn);

                CREATE TABLE DetailReturnPembelian (
                    IdDetailReturnPembelian INT IDENTITY(1,1) PRIMARY KEY,
                    IdReturnPembelian INT NOT NULL FOREIGN KEY REFERENCES ReturnPembelian(IdReturnPembelian) ON DELETE CASCADE,
                    IdDetailPembelian INT NOT NULL FOREIGN KEY REFERENCES DetailPembelian(IdDetailPembelian),
                    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
                    NamaSparepart NVARCHAR(100) NOT NULL,
                    JumlahReturn INT NOT NULL CHECK (JumlahReturn > 0),
                    HargaBeli DECIMAL(18,2) NOT NULL,
                    Subtotal DECIMAL(18,2) NOT NULL,
                    Alasan NVARCHAR(255) NULL
                );

                CREATE TABLE ReturnPenjualan (
                    IdReturnPenjualan INT IDENTITY(1,1) PRIMARY KEY,
                    NoReturn NVARCHAR(30) NOT NULL UNIQUE,
                    TanggalReturn DATETIME NOT NULL DEFAULT GETDATE(),
                    IdPenjualan INT NOT NULL FOREIGN KEY REFERENCES Penjualan(IdPenjualan),
                    TotalReturn DECIMAL(18,2) NOT NULL DEFAULT 0,
                    StatusReturn NVARCHAR(20) NOT NULL DEFAULT 'Pending'
                        CHECK (StatusReturn IN ('Pending','Approved','Rejected')),
                    Alasan NVARCHAR(255) NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    CreatedBy INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
                    ApprovedAt DATETIME NULL,
                    ApprovedBy INT NULL FOREIGN KEY REFERENCES Users(IdUser)
                );
                CREATE INDEX IX_ReturnPenjualan_NoReturn ON ReturnPenjualan(NoReturn);
                CREATE INDEX IX_ReturnPenjualan_TanggalReturn ON ReturnPenjualan(TanggalReturn);

                CREATE TABLE DetailReturnPenjualan (
                    IdDetailReturnPenjualan INT IDENTITY(1,1) PRIMARY KEY,
                    IdReturnPenjualan INT NOT NULL FOREIGN KEY REFERENCES ReturnPenjualan(IdReturnPenjualan) ON DELETE CASCADE,
                    IdDetailPenjualanSparepart INT NOT NULL FOREIGN KEY REFERENCES DetailPenjualanSparepart(IdDetailPenjualanSparepart),
                    IdSparepart INT NOT NULL FOREIGN KEY REFERENCES Spareparts(IdSparepart),
                    NamaSparepart NVARCHAR(100) NOT NULL,
                    JumlahReturn INT NOT NULL CHECK (JumlahReturn > 0),
                    HargaJual DECIMAL(18,2) NOT NULL,
                    Subtotal DECIMAL(18,2) NOT NULL,
                    Alasan NVARCHAR(255) NULL
                );";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand(@"
                DROP TABLE IF EXISTS DetailReturnPenjualan;
                DROP TABLE IF EXISTS ReturnPenjualan;
                DROP TABLE IF EXISTS DetailReturnPembelian;
                DROP TABLE IF EXISTS ReturnPembelian;", conn, tx).ExecuteNonQuery();
        }
    }
}
