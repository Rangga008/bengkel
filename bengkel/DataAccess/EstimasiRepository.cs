using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class EstimasiRepository
    {
        public bool CreateEstimasi(Estimasi estimasi, List<DetailEstimasiSparepart> detailSpareparts, List<DetailEstimasiService> detailServices)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert Estimasi Header
                        string queryHeader = @"
                            INSERT INTO Estimasi (NoEstimasi, TanggalEstimasi, NamaCustomer, TeleponCustomer, NomorPlat, Keluhan,
                                SubtotalSparepart, SubtotalJasa, EstimasiTotal, StatusEstimasi, Keterangan, CreatedAt, CreatedBy)
                            VALUES (@No, @Tanggal, @Customer, @Telp, @Plat, @Keluhan, @SubSP, @SubJasa, @Total, @Status, @Ket, @CreatedAt, @CreatedBy);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        
                        int estimasiId;
                        using (var command = new SqlCommand(queryHeader, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@No", estimasi.NoEstimasi);
                            command.Parameters.AddWithValue("@Tanggal", estimasi.TanggalEstimasi);
                            command.Parameters.AddWithValue("@Customer", (object?)estimasi.NamaCustomer ?? DBNull.Value);
                            command.Parameters.AddWithValue("@Telp", (object?)estimasi.TeleponCustomer ?? DBNull.Value);
                            command.Parameters.AddWithValue("@Plat", (object?)estimasi.NomorPlat ?? DBNull.Value);
                            command.Parameters.AddWithValue("@Keluhan", (object?)estimasi.Keluhan ?? DBNull.Value);
                            command.Parameters.AddWithValue("@SubSP", estimasi.SubtotalSparepart);
                            command.Parameters.AddWithValue("@SubJasa", estimasi.SubtotalJasa);
                            command.Parameters.AddWithValue("@Total", estimasi.EstimasiTotal);
                            command.Parameters.AddWithValue("@Status", estimasi.StatusEstimasi.ToString());
                            command.Parameters.AddWithValue("@Ket", (object?)estimasi.Keterangan ?? DBNull.Value);
                            command.Parameters.AddWithValue("@CreatedAt", estimasi.CreatedAt);
                            command.Parameters.AddWithValue("@CreatedBy", estimasi.CreatedBy);
                            
                            estimasiId = (int)command.ExecuteScalar()!;
                            estimasi.IdEstimasi = estimasiId;
                        }

                        // 2. Insert Detail Sparepart
                        if (detailSpareparts.Count > 0)
                        {
                            string queryDetailSP = @"
                                INSERT INTO DetailEstimasiSparepart (IdEstimasi, IdSparepart, NamaSparepart, Jumlah, HargaJual, Subtotal)
                                VALUES (@IdEstimasi, @IdSparepart, @Nama, @Jumlah, @Harga, @Subtotal)";
                            
                            foreach (var detail in detailSpareparts)
                            {
                                using (var command = new SqlCommand(queryDetailSP, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@IdEstimasi", estimasiId);
                                    command.Parameters.AddWithValue("@IdSparepart", detail.IdSparepart);
                                    command.Parameters.AddWithValue("@Nama", detail.NamaSparepart);
                                    command.Parameters.AddWithValue("@Jumlah", detail.Jumlah);
                                    command.Parameters.AddWithValue("@Harga", detail.HargaJual);
                                    command.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                    
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        // 3. Insert Detail Service
                        if (detailServices.Count > 0)
                        {
                            string queryDetailSrv = @"
                                INSERT INTO DetailEstimasiService (IdEstimasi, IdService, NamaService, Jumlah, BiayaJasa, Subtotal)
                                VALUES (@IdEstimasi, @IdService, @Nama, @Jumlah, @Biaya, @Subtotal)";
                            
                            foreach (var detail in detailServices)
                            {
                                using (var command = new SqlCommand(queryDetailSrv, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@IdEstimasi", estimasiId);
                                    command.Parameters.AddWithValue("@IdService", detail.IdService);
                                    command.Parameters.AddWithValue("@Nama", detail.NamaService);
                                    command.Parameters.AddWithValue("@Jumlah", detail.Jumlah);
                                    command.Parameters.AddWithValue("@Biaya", detail.BiayaJasa);
                                    command.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                    
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        Logger.LogInfo($"Estimasi {estimasi.NoEstimasi} created successfully");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError($"Error creating estimasi {estimasi.NoEstimasi}, transaction rolled back", ex);
                        throw;
                    }
                }
            }
        }

        public List<Estimasi> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            var estimasis = new List<Estimasi>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT e.*, u.NamaLengkap AS CreatedByName
                        FROM Estimasi e
                        LEFT JOIN Users u ON e.CreatedBy = u.IdUser
                        WHERE 1=1";
                    
                    if (startDate.HasValue)
                        query += " AND e.TanggalEstimasi >= @StartDate";
                    if (endDate.HasValue)
                        query += " AND e.TanggalEstimasi <= @EndDate";
                    
                    query += " ORDER BY e.TanggalEstimasi DESC";
                    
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
                                estimasis.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting estimasi list", ex);
                throw;
            }
            return estimasis;
        }

        public Estimasi? GetById(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT e.*, u.NamaLengkap AS CreatedByName
                        FROM Estimasi e
                        LEFT JOIN Users u ON e.CreatedBy = u.IdUser
                        WHERE e.IdEstimasi = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting estimasi {id}", ex);
                throw;
            }
            return null;
        }

        public bool UpdateStatus(int id, EstimationStatus status, int? updatedBy = null)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Estimasi 
                        SET StatusEstimasi = @Status,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE IdEstimasi = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@Status", status.ToString());
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@UpdatedBy", (object?)updatedBy ?? DBNull.Value);
                        
                        int affected = command.ExecuteNonQuery();
                        Logger.LogInfo($"Estimasi {id} status updated to {status}");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating estimasi status {id}", ex);
                throw;
            }
        }

        public (List<DetailEstimasiSparepart> Spareparts, List<DetailEstimasiService> Services) GetDetails(int idEstimasi)
        {
            var spareparts = new List<DetailEstimasiSparepart>();
            var services = new List<DetailEstimasiService>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    // Spareparts
                    string querySP = "SELECT * FROM DetailEstimasiSparepart WHERE IdEstimasi = @Id";
                    using (var cmd = new SqlCommand(querySP, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idEstimasi);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                spareparts.Add(new DetailEstimasiSparepart
                                {
                                    IdDetailEstimasiSparepart = reader.GetInt32(reader.GetOrdinal("IdDetailEstimasiSparepart")),
                                    IdEstimasi = reader.GetInt32(reader.GetOrdinal("IdEstimasi")),
                                    IdSparepart = reader.GetInt32(reader.GetOrdinal("IdSparepart")),
                                    NamaSparepart = reader.GetString(reader.GetOrdinal("NamaSparepart")),
                                    Jumlah = reader.GetInt32(reader.GetOrdinal("Jumlah")),
                                    HargaJual = reader.GetDecimal(reader.GetOrdinal("HargaJual")),
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal"))
                                });
                            }
                        }
                    }
                    // Services
                    string querySrv = "SELECT * FROM DetailEstimasiService WHERE IdEstimasi = @Id";
                    using (var cmd = new SqlCommand(querySrv, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idEstimasi);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                services.Add(new DetailEstimasiService
                                {
                                    IdDetailEstimasiService = reader.GetInt32(reader.GetOrdinal("IdDetailEstimasiService")),
                                    IdEstimasi = reader.GetInt32(reader.GetOrdinal("IdEstimasi")),
                                    IdService = reader.GetInt32(reader.GetOrdinal("IdService")),
                                    NamaService = reader.GetString(reader.GetOrdinal("NamaService")),
                                    Jumlah = reader.GetInt32(reader.GetOrdinal("Jumlah")),
                                    BiayaJasa = reader.GetDecimal(reader.GetOrdinal("BiayaJasa")),
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting estimasi details {idEstimasi}", ex);
                throw;
            }
            return (spareparts, services);
        }

        public bool MarkConverted(int idEstimasi, int idPenjualan, int? updatedBy = null)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Estimasi 
                        SET StatusEstimasi = 'Converted',
                            IdPenjualan = @IdPenjualan,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE IdEstimasi = @Id";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idEstimasi);
                        cmd.Parameters.AddWithValue("@IdPenjualan", idPenjualan);
                        cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        cmd.Parameters.AddWithValue("@UpdatedBy", (object?)updatedBy ?? DBNull.Value);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error marking estimasi {idEstimasi} as converted", ex);
                throw;
            }
        }

        public string GenerateNoEstimasi()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Estimasi 
                        WHERE CAST(TanggalEstimasi AS DATE) = CAST(GETDATE() AS DATE)";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        int count = (int)command.ExecuteScalar()!;
                        string dateStr = DateTime.Now.ToString("yyyyMMdd");
                        string seqStr = (count + 1).ToString("D3");
                        return $"EST-{dateStr}-{seqStr}";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error generating no estimasi", ex);
                throw;
            }
        }

        // ── Hard Delete (Admin only – cascades detail tables) ────────────
        public (bool Success, string Message) DeleteEstimasi(int id)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                // Block if Converted AND still linked to a Penjualan
                // (If IdPenjualan is NULL, the linked penjualan was already deleted — allow deletion)
                string statusRaw; bool hasPenjualan;
                using (var chk = new SqlCommand(
                    "SELECT StatusEstimasi, IdPenjualan FROM Estimasi WHERE IdEstimasi=@id", conn))
                {
                    chk.Parameters.AddWithValue("@id", id);
                    using var rdr = chk.ExecuteReader();
                    if (!rdr.Read()) return (false, "Data estimasi tidak ditemukan.");
                    statusRaw   = rdr.GetString(0);
                    hasPenjualan = !rdr.IsDBNull(1);
                }
                if (statusRaw == "Converted" && hasPenjualan)
                    return (false, "Estimasi sudah dikonversi ke penjualan. Hapus penjualan terkait terlebih dahulu.");

                // Hard delete (DetailEstimasiSparepart + DetailEstimasiService cascade automatically)
                using (var del = new SqlCommand("DELETE FROM Estimasi WHERE IdEstimasi=@id", conn))
                {
                    del.Parameters.AddWithValue("@id", id);
                    del.ExecuteNonQuery();
                }
                return (true, "Estimasi berhasil dihapus permanen.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error DeleteEstimasi", ex);
                return (false, $"Gagal menghapus estimasi: {ex.Message}");
            }
        }

        private Estimasi MapFromReader(SqlDataReader reader)
        {
            return new Estimasi
            {
                IdEstimasi = reader.GetInt32(reader.GetOrdinal("IdEstimasi")),
                NoEstimasi = reader.GetString(reader.GetOrdinal("NoEstimasi")),
                TanggalEstimasi = reader.GetDateTime(reader.GetOrdinal("TanggalEstimasi")),
                NamaCustomer = reader.IsDBNull(reader.GetOrdinal("NamaCustomer")) ? null : reader.GetString(reader.GetOrdinal("NamaCustomer")),
                TeleponCustomer = reader.IsDBNull(reader.GetOrdinal("TeleponCustomer")) ? null : reader.GetString(reader.GetOrdinal("TeleponCustomer")),
                NomorPlat = reader.IsDBNull(reader.GetOrdinal("NomorPlat")) ? null : reader.GetString(reader.GetOrdinal("NomorPlat")),
                Keluhan = reader.IsDBNull(reader.GetOrdinal("Keluhan")) ? null : reader.GetString(reader.GetOrdinal("Keluhan")),
                SubtotalSparepart = reader.GetDecimal(reader.GetOrdinal("SubtotalSparepart")),
                SubtotalJasa = reader.GetDecimal(reader.GetOrdinal("SubtotalJasa")),
                EstimasiTotal = reader.GetDecimal(reader.GetOrdinal("EstimasiTotal")),
                StatusEstimasi = Enum.Parse<EstimationStatus>(reader.GetString(reader.GetOrdinal("StatusEstimasi"))),
                IdPenjualan = reader.IsDBNull(reader.GetOrdinal("IdPenjualan")) ? null : reader.GetInt32(reader.GetOrdinal("IdPenjualan")),
                Keterangan = reader.IsDBNull(reader.GetOrdinal("Keterangan")) ? null : reader.GetString(reader.GetOrdinal("Keterangan")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                CreatedBy = reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                CreatedByName = reader.IsDBNull(reader.GetOrdinal("CreatedByName")) ? null : reader.GetString(reader.GetOrdinal("CreatedByName"))
            };
        }
    }
}
