using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class PenjualanRepository
    {
        private readonly SparepartRepository _sparepartRepo;

        public PenjualanRepository()
        {
            _sparepartRepo = new SparepartRepository();
        }

        /// <summary>
        /// Create Penjualan dengan sparepart dan service (ACID Transaction)
        /// </summary>
        public bool CreatePenjualan(Penjualan penjualan, List<DetailPenjualanSparepart> detailSpareparts, List<DetailPenjualanService> detailServices)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert Penjualan Header
                        string queryHeader = @"
                            INSERT INTO Penjualan (NoPenjualan, TanggalPenjualan, NamaCustomer, TeleponCustomer, NomorPlat, 
                                SubtotalSparepart, SubtotalJasa, Diskon, TotalBiaya, TotalProfit, StatusPenjualan, Keterangan, CreatedAt, CreatedBy)
                            VALUES (@No, @Tanggal, @Customer, @Telp, @Plat, @SubtotalSP, @SubtotalJasa, @Diskon, @Total, @Profit, @Status, @Ket, @CreatedAt, @CreatedBy);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        
                        int penjualanId;
                        using (var command = new SqlCommand(queryHeader, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@No", penjualan.NoPenjualan);
                            command.Parameters.AddWithValue("@Tanggal", penjualan.TanggalPenjualan);
                            command.Parameters.AddWithValue("@Customer", (object?)penjualan.NamaCustomer ?? DBNull.Value);
                            command.Parameters.AddWithValue("@Telp", (object?)penjualan.TeleponCustomer ?? DBNull.Value);
                            command.Parameters.AddWithValue("@Plat", (object?)penjualan.NomorPlat ?? DBNull.Value);
                            command.Parameters.AddWithValue("@SubtotalSP", penjualan.SubtotalSparepart);
                            command.Parameters.AddWithValue("@SubtotalJasa", penjualan.SubtotalJasa);
                            command.Parameters.AddWithValue("@Diskon", penjualan.Diskon);
                            command.Parameters.AddWithValue("@Total", penjualan.TotalBiaya);
                            command.Parameters.AddWithValue("@Profit", penjualan.TotalProfit);
                            command.Parameters.AddWithValue("@Status", penjualan.StatusPenjualan.ToString());
                            command.Parameters.AddWithValue("@Ket", (object?)penjualan.Keterangan ?? DBNull.Value);
                            command.Parameters.AddWithValue("@CreatedAt", penjualan.CreatedAt);
                            command.Parameters.AddWithValue("@CreatedBy", penjualan.CreatedBy);
                            
                            penjualanId = (int)command.ExecuteScalar()!;
                            penjualan.IdPenjualan = penjualanId;
                        }

                        // 2. Insert Detail Sparepart
                        if (detailSpareparts.Count > 0)
                        {
                            string queryDetailSP = @"
                                INSERT INTO DetailPenjualanSparepart (IdPenjualan, IdSparepart, NamaSparepart, Jumlah, HargaBeli, HargaJual, Subtotal, Profit, Keterangan)
                                VALUES (@IdPenjualan, @IdSparepart, @Nama, @Jumlah, @HargaBeli, @HargaJual, @Subtotal, @Profit, @Ket)";
                            
                            foreach (var detail in detailSpareparts)
                            {
                                using (var command = new SqlCommand(queryDetailSP, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@IdPenjualan", penjualanId);
                                    command.Parameters.AddWithValue("@IdSparepart", detail.IdSparepart);
                                    command.Parameters.AddWithValue("@Nama", detail.NamaSparepart);
                                    command.Parameters.AddWithValue("@Jumlah", detail.Jumlah);
                                    command.Parameters.AddWithValue("@HargaBeli", detail.HargaBeli);
                                    command.Parameters.AddWithValue("@HargaJual", detail.HargaJual);
                                    command.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                    command.Parameters.AddWithValue("@Profit", detail.Profit);
                                    command.Parameters.AddWithValue("@Ket", (object?)detail.Keterangan ?? DBNull.Value);
                                    
                                    command.ExecuteNonQuery();
                                }

                                // Validasi stok
                                var sparepart = _sparepartRepo.GetById(detail.IdSparepart);
                                if (sparepart == null)
                                {
                                    throw new Exception($"Sparepart {detail.NamaSparepart} tidak ditemukan");
                                }
                                if (sparepart.Stok < detail.Jumlah)
                                {
                                    throw new Exception($"Stok {detail.NamaSparepart} tidak mencukupi. Tersedia: {sparepart.Stok}");
                                }

                                // Update Stok (KURANGI)
                                int newStok = sparepart.Stok - detail.Jumlah;
                                _sparepartRepo.UpdateStok(detail.IdSparepart, newStok, transaction);
                            }
                        }

                        // 3. Insert Detail Service
                        if (detailServices.Count > 0)
                        {
                            string queryDetailSrv = @"
                                INSERT INTO DetailPenjualanService (IdPenjualan, IdService, NamaService, Jumlah, BiayaJasa, Subtotal, NamaMekanik, Keterangan)
                                VALUES (@IdPenjualan, @IdService, @Nama, @Jumlah, @Biaya, @Subtotal, @Mekanik, @Ket)";
                            
                            foreach (var detail in detailServices)
                            {
                                using (var command = new SqlCommand(queryDetailSrv, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@IdPenjualan", penjualanId);
                                    command.Parameters.AddWithValue("@IdService", detail.IdService);
                                    command.Parameters.AddWithValue("@Nama", detail.NamaService);
                                    command.Parameters.AddWithValue("@Jumlah", detail.Jumlah);
                                    command.Parameters.AddWithValue("@Biaya", detail.BiayaJasa);
                                    command.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                    command.Parameters.AddWithValue("@Mekanik", (object?)detail.NamaMekanik ?? DBNull.Value);
                                    command.Parameters.AddWithValue("@Ket", (object?)detail.Keterangan ?? DBNull.Value);
                                    
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        Logger.LogInfo($"Penjualan {penjualan.NoPenjualan} created successfully");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError($"Error creating penjualan {penjualan.NoPenjualan}, transaction rolled back", ex);
                        throw;
                    }
                }
            }
        }

        public List<Penjualan> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            var penjualans = new List<Penjualan>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT p.*, u.NamaLengkap AS CreatedByName
                        FROM Penjualan p
                        LEFT JOIN Users u ON p.CreatedBy = u.IdUser
                        WHERE 1=1";
                    
                    if (startDate.HasValue)
                        query += " AND p.TanggalPenjualan >= @StartDate";
                    if (endDate.HasValue)
                        query += " AND p.TanggalPenjualan <= @EndDate";
                    
                    query += " ORDER BY p.TanggalPenjualan DESC";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        if (startDate.HasValue)
                            command.Parameters.AddWithValue("@StartDate", startDate.Value);
                        if (endDate.HasValue)
                            command.Parameters.AddWithValue("@EndDate", endDate.Value);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                penjualans.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting penjualan list", ex);
                throw;
            }
            return penjualans;
        }

        public Penjualan? GetById(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT p.*, u.NamaLengkap AS CreatedByName
                        FROM Penjualan p
                        LEFT JOIN Users u ON p.CreatedBy = u.IdUser
                        WHERE p.IdPenjualan = @Id";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                                return MapFromReader(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting penjualan {id}", ex);
                throw;
            }
            return null;
        }

        public List<DetailPenjualanSparepart> GetDetailSpareparts(int idPenjualan)
        {
            var details = new List<DetailPenjualanSparepart>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM DetailPenjualanSparepart WHERE IdPenjualan = @Id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", idPenjualan);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                details.Add(new DetailPenjualanSparepart
                                {
                                    IdDetailPenjualanSparepart = reader.GetInt32(reader.GetOrdinal("IdDetailPenjualanSparepart")),
                                    IdPenjualan = reader.GetInt32(reader.GetOrdinal("IdPenjualan")),
                                    IdSparepart = reader.GetInt32(reader.GetOrdinal("IdSparepart")),
                                    NamaSparepart = reader.GetString(reader.GetOrdinal("NamaSparepart")),
                                    Jumlah = reader.GetInt32(reader.GetOrdinal("Jumlah")),
                                    HargaBeli = reader.GetDecimal(reader.GetOrdinal("HargaBeli")),
                                    HargaJual = reader.GetDecimal(reader.GetOrdinal("HargaJual")),
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    Profit = reader.GetDecimal(reader.GetOrdinal("Profit")),
                                    Keterangan = reader.IsDBNull(reader.GetOrdinal("Keterangan")) ? null : reader.GetString(reader.GetOrdinal("Keterangan"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting detail penjualan sparepart {idPenjualan}", ex);
                throw;
            }
            return details;
        }

        public List<DetailPenjualanService> GetDetailServices(int idPenjualan)
        {
            var details = new List<DetailPenjualanService>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM DetailPenjualanService WHERE IdPenjualan = @Id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", idPenjualan);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                details.Add(new DetailPenjualanService
                                {
                                    IdDetailPenjualanService = reader.GetInt32(reader.GetOrdinal("IdDetailPenjualanService")),
                                    IdPenjualan = reader.GetInt32(reader.GetOrdinal("IdPenjualan")),
                                    IdService = reader.GetInt32(reader.GetOrdinal("IdService")),
                                    NamaService = reader.GetString(reader.GetOrdinal("NamaService")),
                                    Jumlah = reader.GetInt32(reader.GetOrdinal("Jumlah")),
                                    BiayaJasa = reader.GetDecimal(reader.GetOrdinal("BiayaJasa")),
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    NamaMekanik = reader.IsDBNull(reader.GetOrdinal("NamaMekanik")) ? null : reader.GetString(reader.GetOrdinal("NamaMekanik")),
                                    Keterangan = reader.IsDBNull(reader.GetOrdinal("Keterangan")) ? null : reader.GetString(reader.GetOrdinal("Keterangan"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting detail penjualan service {idPenjualan}", ex);
                throw;
            }
            return details;
        }

        public string GenerateNoPenjualan()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Penjualan 
                        WHERE CAST(TanggalPenjualan AS DATE) = CAST(GETDATE() AS DATE)";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        int count = (int)command.ExecuteScalar()!;
                        string dateStr = DateTime.Now.ToString("yyyyMMdd");
                        string seqStr = (count + 1).ToString("D3");
                        return $"PJ-{dateStr}-{seqStr}";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error generating no penjualan", ex);
                throw;
            }
        }

        /// <summary>Returns top-N selling spareparts within the last <paramref name="days"/> days.</summary>
        public List<(string NamaSparepart, int TotalQty, decimal TotalRevenue)> GetTopSellingSpareparts(int topN = 5, int days = 30)
        {
            var result = new List<(string, int, decimal)>();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = $@"
                    SELECT TOP {topN}
                        dp.NamaSparepart,
                        SUM(dp.Jumlah)   AS TotalQty,
                        SUM(dp.Subtotal) AS TotalRevenue
                    FROM DetailPenjualanSparepart dp
                    INNER JOIN Penjualan p ON p.IdPenjualan = dp.IdPenjualan
                    WHERE p.TanggalPenjualan >= @From
                      AND p.StatusPenjualan  <> 'Cancelled'
                    GROUP BY dp.NamaSparepart
                    ORDER BY SUM(dp.Jumlah) DESC";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@From", DateTime.Today.AddDays(-days));
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                    result.Add((
                        rdr.GetString(0),
                        rdr.GetInt32(1),
                        rdr.GetDecimal(2)));
            }
            catch (Exception ex) { Logger.LogError("Error GetTopSellingSpareparts", ex); }
            return result;
        }

        /// <summary>Returns top-N selling services within the last <paramref name="days"/> days.</summary>
        public List<(string NamaJasa, int TotalQty, decimal TotalRevenue)> GetTopSellingServices(int topN = 5, int days = 30)
        {
            var result = new List<(string, int, decimal)>();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string sql = $@"
                    SELECT TOP {topN}
                        dj.NamaJasa,
                        SUM(dj.Jumlah)   AS TotalQty,
                        SUM(dj.Subtotal) AS TotalRevenue
                    FROM DetailPenjualanService dj
                    INNER JOIN Penjualan p ON p.IdPenjualan = dj.IdPenjualan
                    WHERE p.TanggalPenjualan >= @From
                      AND p.StatusPenjualan  <> 'Cancelled'
                    GROUP BY dj.NamaJasa
                    ORDER BY SUM(dj.Jumlah) DESC";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@From", DateTime.Today.AddDays(-days));
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                    result.Add((
                        rdr.GetString(0),
                        rdr.GetInt32(1),
                        rdr.GetDecimal(2)));
            }
            catch (Exception ex) { Logger.LogError("Error GetTopSellingServices", ex); }
            return result;
        }

        // ── Soft Cancel (Karyawan – restores stock, keeps record) ─────────
        public (bool Success, string Message) CancelPenjualan(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                // 1. Check exists + current status
                string? no; string? status;
                using (var chk = new SqlCommand(
                    "SELECT NoPenjualan, StatusPenjualan FROM Penjualan WHERE IdPenjualan=@id", conn, tx))
                {
                    chk.Parameters.AddWithValue("@id", id);
                    using var rdr = chk.ExecuteReader();
                    if (!rdr.Read()) return (false, "Data penjualan tidak ditemukan.");
                    no = rdr.GetString(0); status = rdr.GetString(1);
                }
                if (status == "Cancelled")
                    return (false, "Penjualan sudah dibatalkan sebelumnya.");

                // 2. Block if active return exists
                using (var rc = new SqlCommand(
                    "SELECT COUNT(*) FROM ReturnPenjualan WHERE IdPenjualan=@id AND StatusReturn<>'Rejected'", conn, tx))
                {
                    rc.Parameters.AddWithValue("@id", id);
                    if ((int)rc.ExecuteScalar()! > 0)
                        return (false, "Tidak dapat membatalkan: ada return aktif. Tolak return terlebih dahulu.");
                }

                // 3. Restore sparepart stock
                var details = new List<(int IdSp, int Jml)>();
                using (var det = new SqlCommand(
                    "SELECT IdSparepart, Jumlah FROM DetailPenjualanSparepart WHERE IdPenjualan=@id", conn, tx))
                {
                    det.Parameters.AddWithValue("@id", id);
                    using var rdr = det.ExecuteReader();
                    while (rdr.Read()) details.Add((rdr.GetInt32(0), rdr.GetInt32(1)));
                }
                foreach (var (idSp, jml) in details)
                {
                    var sp = _sparepartRepo.GetById(idSp);
                    if (sp != null) _sparepartRepo.UpdateStok(idSp, sp.Stok + jml, tx);
                }

                // 4. Set status Cancelled + reset linked Estimasi back to Approved
                using (var upd = new SqlCommand(
                    "UPDATE Penjualan SET StatusPenjualan='Cancelled' WHERE IdPenjualan=@id", conn, tx))
                {
                    upd.Parameters.AddWithValue("@id", id);
                    upd.ExecuteNonQuery();
                }
                // Reset Estimasi so it can be re-converted
                using (var est = new SqlCommand(
                    "UPDATE Estimasi SET StatusEstimasi='Approved', IdPenjualan=NULL WHERE IdPenjualan=@id AND StatusEstimasi='Converted'", conn, tx))
                {
                    est.Parameters.AddWithValue("@id", id);
                    est.ExecuteNonQuery();
                }
                tx.Commit();
                return (true, $"Penjualan {no} berhasil dibatalkan.");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                Logger.LogError("Error CancelPenjualan", ex);
                return (false, $"Gagal membatalkan: {ex.Message}");
            }
        }

        // ── Hard Delete (Admin only – restores stock, cascades details) ──────
        public (bool Success, string Message) DeletePenjualan(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                // 1. Check exists
                object? raw;
                using (var chk = new SqlCommand("SELECT NoPenjualan FROM Penjualan WHERE IdPenjualan=@id", conn, tx))
                {
                    chk.Parameters.AddWithValue("@id", id);
                    raw = chk.ExecuteScalar();
                }
                if (raw == null) return (false, "Data penjualan tidak ditemukan.");
                string noPenjualan = raw.ToString()!;

                // 2. Cascade delete related ReturnPenjualan (detail first, then header)
                using (var drd = new SqlCommand(
                    "DELETE FROM DetailReturnPenjualan WHERE IdReturnPenjualan IN (SELECT IdReturnPenjualan FROM ReturnPenjualan WHERE IdPenjualan=@id)", conn, tx))
                {
                    drd.Parameters.AddWithValue("@id", id);
                    drd.ExecuteNonQuery();
                }
                using (var drh = new SqlCommand("DELETE FROM ReturnPenjualan WHERE IdPenjualan=@id", conn, tx))
                {
                    drh.Parameters.AddWithValue("@id", id);
                    drh.ExecuteNonQuery();
                }

                // 3. Unlink Estimasi (unconditionally NULL FK; only reset status if Converted)
                using (var ul = new SqlCommand(
                    "UPDATE Estimasi SET IdPenjualan=NULL, StatusEstimasi=CASE WHEN StatusEstimasi='Converted' THEN 'Approved' ELSE StatusEstimasi END WHERE IdPenjualan=@id", conn, tx))
                {
                    ul.Parameters.AddWithValue("@id", id);
                    ul.ExecuteNonQuery();
                }

                // 4. Restore sparepart stock from detail
                using (var det = new SqlCommand(
                    "SELECT IdSparepart, Jumlah FROM DetailPenjualanSparepart WHERE IdPenjualan=@id", conn, tx))
                {
                    det.Parameters.AddWithValue("@id", id);
                    using var rdr = det.ExecuteReader();
                    var items = new List<(int IdSP, int Jml)>();
                    while (rdr.Read()) items.Add((rdr.GetInt32(0), rdr.GetInt32(1)));
                    rdr.Close();
                    foreach (var (idSP, jml) in items)
                    {
                        int currentStok;
                        using (var gs = new SqlCommand("SELECT Stok FROM Spareparts WHERE IdSparepart=@sp", conn, tx))
                        {
                            gs.Parameters.AddWithValue("@sp", idSP);
                            currentStok = Convert.ToInt32(gs.ExecuteScalar() ?? 0);
                        }
                        _sparepartRepo.UpdateStok(idSP, currentStok + jml, tx);
                    }
                }

                // 5. Hard delete (DetailPenjualanSparepart + DetailPenjualanService cascade automatically)
                using (var del = new SqlCommand("DELETE FROM Penjualan WHERE IdPenjualan=@id", conn, tx))
                {
                    del.Parameters.AddWithValue("@id", id);
                    del.ExecuteNonQuery();
                }

                tx.Commit();
                return (true, $"Penjualan {noPenjualan} berhasil dihapus permanen. Stok sparepart telah dikembalikan.");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                Logger.LogError("Error DeletePenjualan", ex);
                return (false, $"Gagal menghapus penjualan: {ex.Message}");
            }
        }


        private Penjualan MapFromReader(SqlDataReader reader)
        {
            return new Penjualan
            {
                IdPenjualan = reader.GetInt32(reader.GetOrdinal("IdPenjualan")),
                NoPenjualan = reader.GetString(reader.GetOrdinal("NoPenjualan")),
                TanggalPenjualan = reader.GetDateTime(reader.GetOrdinal("TanggalPenjualan")),
                NamaCustomer = reader.IsDBNull(reader.GetOrdinal("NamaCustomer")) ? null : reader.GetString(reader.GetOrdinal("NamaCustomer")),
                TeleponCustomer = reader.IsDBNull(reader.GetOrdinal("TeleponCustomer")) ? null : reader.GetString(reader.GetOrdinal("TeleponCustomer")),
                NomorPlat = reader.IsDBNull(reader.GetOrdinal("NomorPlat")) ? null : reader.GetString(reader.GetOrdinal("NomorPlat")),
                SubtotalSparepart = reader.GetDecimal(reader.GetOrdinal("SubtotalSparepart")),
                SubtotalJasa = reader.GetDecimal(reader.GetOrdinal("SubtotalJasa")),
                Diskon = reader.GetDecimal(reader.GetOrdinal("Diskon")),
                TotalBiaya = reader.GetDecimal(reader.GetOrdinal("TotalBiaya")),
                TotalProfit = reader.GetDecimal(reader.GetOrdinal("TotalProfit")),
                StatusPenjualan = Enum.Parse<TransactionStatus>(reader.GetString(reader.GetOrdinal("StatusPenjualan"))),
                Keterangan = reader.IsDBNull(reader.GetOrdinal("Keterangan")) ? null : reader.GetString(reader.GetOrdinal("Keterangan")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                CreatedBy = reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                CreatedByName = reader.IsDBNull(reader.GetOrdinal("CreatedByName")) ? null : reader.GetString(reader.GetOrdinal("CreatedByName"))
            };
        }
    }
}
