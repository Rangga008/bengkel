using System.Data.SqlClient;

namespace bengkel.Migrations.Seeders
{
    /// <summary>Seeds Suppliers, Spareparts, and Services master data (skips if already populated).</summary>
    public class S001_MasterData : IMigrationSeeder
    {
        public int Order => 1;
        public string Name => "Master Data (Suppliers, Spareparts, Services)";

        public void Seed(SqlConnection conn)
        {
            // ── Suppliers ──────────────────────────────────────────────────────
            int supplierCount = (int)new SqlCommand(
                "SELECT COUNT(*) FROM Suppliers;", conn).ExecuteScalar()!;
            if (supplierCount == 0)
            {
                var sql = @"
                    INSERT INTO Suppliers (KodeSupplier, NamaSupplier, Alamat, Telepon, ContactPerson)
                    VALUES
                        ('SUP001','PT Sparepart Motor Indonesia','Jl. Sudirman No. 123, Jakarta','021-5551234','Budi Santoso'),
                        ('SUP002','CV Jaya Spare Part','Jl. Gatot Subroto No. 456, Bandung','022-7771234','Andi Wijaya'),
                        ('SUP003','UD Berkah Motor','Jl. Ahmad Yani No. 789, Surabaya','031-8881234','Siti Nurhaliza');";
                new SqlCommand(sql, conn).ExecuteNonQuery();
            }

            // ── Spareparts ─────────────────────────────────────────────────────
            int spareCount = (int)new SqlCommand(
                "SELECT COUNT(*) FROM Spareparts;", conn).ExecuteScalar()!;
            if (spareCount == 0)
            {
                var sql = @"
                    INSERT INTO Spareparts (KodeSparepart,NamaSparepart,Kategori,HargaBeli,HargaJual,Stok,MinimumStok,Satuan,Lokasi)
                    VALUES
                        ('SP001','Oli Mesin SAE 10W-40 1L','Oli & Pelumas',35000,50000,50,10,'Botol','Rak A1'),
                        ('SP002','Ban Luar 80/90-14','Ban & Velg',120000,180000,20,5,'Pcs','Rak B1'),
                        ('SP003','Ban Dalam 80/90-14','Ban & Velg',25000,40000,30,10,'Pcs','Rak B1'),
                        ('SP004','Aki Motor 12V 5Ah','Kelistrikan',180000,250000,15,5,'Pcs','Rak C1'),
                        ('SP005','Kampas Rem Depan','Rem',45000,75000,25,8,'Set','Rak D1'),
                        ('SP006','Kampas Rem Belakang','Rem',40000,70000,25,8,'Set','Rak D1'),
                        ('SP007','Filter Oli','Filter',15000,25000,100,20,'Pcs','Rak E1'),
                        ('SP008','Filter Udara','Filter',35000,55000,50,15,'Pcs','Rak E1'),
                        ('SP009','Busi NGK Iridium','Kelistrikan',45000,70000,60,15,'Pcs','Rak C2'),
                        ('SP010','Rantai Motor 428H','Transmisi',85000,130000,20,5,'Pcs','Rak F1'),
                        ('SP011','Gear Depan 14T','Transmisi',45000,75000,30,10,'Pcs','Rak F2'),
                        ('SP012','Gear Belakang 40T','Transmisi',65000,100000,25,8,'Pcs','Rak F2'),
                        ('SP013','Kabel Gas','Kabel',25000,45000,40,10,'Pcs','Rak G1'),
                        ('SP014','Kabel Rem Depan','Kabel',20000,35000,40,10,'Pcs','Rak G1'),
                        ('SP015','Lampu Depan LED','Kelistrikan',150000,220000,15,5,'Pcs','Rak C3'),
                        ('SP016','Lampu Belakang LED','Kelistrikan',80000,120000,20,5,'Pcs','Rak C3'),
                        ('SP017','Spion Kanan','Body & Aksesoris',35000,60000,30,10,'Pcs','Rak H1'),
                        ('SP018','Spion Kiri','Body & Aksesoris',35000,60000,30,10,'Pcs','Rak H1'),
                        ('SP019','CVT Belt','Transmisi',120000,180000,15,5,'Pcs','Rak F3'),
                        ('SP020','Roller CVT','Transmisi',85000,130000,25,8,'Set','Rak F3');";
                new SqlCommand(sql, conn).ExecuteNonQuery();
            }

            // ── Services ───────────────────────────────────────────────────────
            int svcCount = (int)new SqlCommand(
                "SELECT COUNT(*) FROM Services;", conn).ExecuteScalar()!;
            if (svcCount == 0)
            {
                var sql = @"
                    INSERT INTO Services (KodeService,NamaService,Kategori,BiayaJasa,EstimasiWaktu)
                    VALUES
                        ('SRV001','Ganti Oli + Filter','Servis Rutin',25000,15),
                        ('SRV002','Tune Up Motor','Servis Rutin',75000,45),
                        ('SRV003','Ganti Ban','Ban',15000,20),
                        ('SRV004','Tambal Ban','Ban',10000,15),
                        ('SRV005','Service Rem','Rem',50000,30),
                        ('SRV006','Ganti Kampas Rem','Rem',35000,25),
                        ('SRV007','Service CVT','Transmisi',100000,60),
                        ('SRV008','Ganti Rantai & Gear','Transmisi',50000,40),
                        ('SRV009','Cuci Motor','Perawatan',15000,20),
                        ('SRV010','Cuci Motor + Salon','Perawatan',50000,60),
                        ('SRV011','Ganti Aki','Kelistrikan',20000,15),
                        ('SRV012','Service Kelistrikan','Kelistrikan',75000,45),
                        ('SRV013','Ganti Lampu','Kelistrikan',15000,10),
                        ('SRV014','Spooring Roda','Roda',35000,30),
                        ('SRV015','Balancing Roda','Roda',25000,20);";
                new SqlCommand(sql, conn).ExecuteNonQuery();
            }
        }
    }
}
