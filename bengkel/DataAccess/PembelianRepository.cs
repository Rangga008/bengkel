using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class PembelianRepository
    {
        private readonly SparepartRepository _sparepartRepo;

        public PembelianRepository()
        {
            _sparepartRepo = new SparepartRepository();
        }

        /// <summary>
        /// Create Pembelian dengan transaction support (ACID)
        /// </summary>
        public bool CreatePembelian(Pembelian pembelian, List<DetailPembelian> details)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert Pembelian Header
                        string queryHeader = @"
                            INSERT INTO Pembelian (NoPembelian, TanggalPembelian, IdSupplier, Subtotal, Diskon, PPN, TotalBiaya, StatusPembelian, Keterangan, CreatedAt, CreatedBy)
                            VALUES (@No, @Tanggal, @Supplier, @Subtotal, @Diskon, @PPN, @Total, @Status, @Ket, @CreatedAt, @CreatedBy);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        
                        int pembelianId;
                        using (var command = new SqlCommand(queryHeader, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@No", pembelian.NoPembelian);
                            command.Parameters.AddWithValue("@Tanggal", pembelian.TanggalPembelian);
                            command.Parameters.AddWithValue("@Supplier", pembelian.IdSupplier);
                            command.Parameters.AddWithValue("@Subtotal", pembelian.Subtotal);
                            command.Parameters.AddWithValue("@Diskon", pembelian.Diskon);
                            command.Parameters.AddWithValue("@PPN", pembelian.PPN);
                            command.Parameters.AddWithValue("@Total", pembelian.TotalBiaya);
                            command.Parameters.AddWithValue("@Status", pembelian.StatusPembelian.ToString());
                            command.Parameters.AddWithValue("@Ket", (object?)pembelian.Keterangan ?? DBNull.Value);
                            command.Parameters.AddWithValue("@CreatedAt", pembelian.CreatedAt);
                            command.Parameters.AddWithValue("@CreatedBy", pembelian.CreatedBy);
                            
                            pembelianId = (int)command.ExecuteScalar()!;
                            pembelian.IdPembelian = pembelianId;
                        }

                        // 2. Insert Detail Pembelian
                        string queryDetail = @"
                            INSERT INTO DetailPembelian (IdPembelian, IdSparepart, NamaSparepart, Jumlah, HargaBeli, Subtotal, Keterangan)
                            VALUES (@IdPembelian, @IdSparepart, @Nama, @Jumlah, @Harga, @Subtotal, @Ket)";
                        
                        foreach (var detail in details)
                        {
                            using (var command = new SqlCommand(queryDetail, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@IdPembelian", pembelianId);
                                command.Parameters.AddWithValue("@IdSparepart", detail.IdSparepart);
                                command.Parameters.AddWithValue("@Nama", detail.NamaSparepart);
                                command.Parameters.AddWithValue("@Jumlah", detail.Jumlah);
                                command.Parameters.AddWithValue("@Harga", detail.HargaBeli);
                                command.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                command.Parameters.AddWithValue("@Ket", (object?)detail.Keterangan ?? DBNull.Value);
                                
                                command.ExecuteNonQuery();
                            }

                            // 3. Update Stok (TAMBAH)
                            var sparepart = _sparepartRepo.GetById(detail.IdSparepart);
                            if (sparepart != null)
                            {
                                int newStok = sparepart.Stok + detail.Jumlah;
                                _sparepartRepo.UpdateStok(detail.IdSparepart, newStok, transaction);
                            }
                        }

                        transaction.Commit();
                        Logger.LogInfo($"Pembelian {pembelian.NoPembelian} created successfully");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError($"Error creating pembelian {pembelian.NoPembelian}, transaction rolled back", ex);
                        throw;
                    }
                }
            }
        }

        public List<Pembelian> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            var pembelians = new List<Pembelian>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT p.*, s.NamaSupplier, u.NamaLengkap AS CreatedByName
                        FROM Pembelian p
                        LEFT JOIN Suppliers s ON p.IdSupplier = s.IdSupplier
                        LEFT JOIN Users u ON p.CreatedBy = u.IdUser
                        WHERE 1=1";
                    
                    if (startDate.HasValue)
                        query += " AND p.TanggalPembelian >= @StartDate";
                    if (endDate.HasValue)
                        query += " AND p.TanggalPembelian <= @EndDate";
                    
                    query += " ORDER BY p.TanggalPembelian DESC";
                    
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
                                pembelians.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting pembelian list", ex);
                throw;
            }
            return pembelians;
        }

        public Pembelian? GetById(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT p.*, s.NamaSupplier, u.NamaLengkap AS CreatedByName
                        FROM Pembelian p
                        LEFT JOIN Suppliers s ON p.IdSupplier = s.IdSupplier
                        LEFT JOIN Users u ON p.CreatedBy = u.IdUser
                        WHERE p.IdPembelian = @Id";
                    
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
                Logger.LogError($"Error getting pembelian {id}", ex);
                throw;
            }
            return null;
        }

        public List<DetailPembelian> GetDetails(int idPembelian)
        {
            var details = new List<DetailPembelian>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM DetailPembelian WHERE IdPembelian = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", idPembelian);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                details.Add(MapDetailFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting detail pembelian {idPembelian}", ex);
                throw;
            }
            return details;
        }

        public string GenerateNoPembelian()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Pembelian 
                        WHERE CAST(TanggalPembelian AS DATE) = CAST(GETDATE() AS DATE)";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        int count = (int)command.ExecuteScalar()!;
                        string dateStr = DateTime.Now.ToString("yyyyMMdd");
                        string seqStr = (count + 1).ToString("D3");
                        return $"PB-{dateStr}-{seqStr}";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error generating no pembelian", ex);
                throw;
            }
        }

        private Pembelian MapFromReader(SqlDataReader reader)
        {
            return new Pembelian
            {
                IdPembelian = reader.GetInt32(reader.GetOrdinal("IdPembelian")),
                NoPembelian = reader.GetString(reader.GetOrdinal("NoPembelian")),
                TanggalPembelian = reader.GetDateTime(reader.GetOrdinal("TanggalPembelian")),
                IdSupplier = reader.GetInt32(reader.GetOrdinal("IdSupplier")),
                NamaSupplier = reader.IsDBNull(reader.GetOrdinal("NamaSupplier")) ? null : reader.GetString(reader.GetOrdinal("NamaSupplier")),
                Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                Diskon = reader.GetDecimal(reader.GetOrdinal("Diskon")),
                PPN = reader.GetDecimal(reader.GetOrdinal("PPN")),
                TotalBiaya = reader.GetDecimal(reader.GetOrdinal("TotalBiaya")),
                StatusPembelian = Enum.Parse<TransactionStatus>(reader.GetString(reader.GetOrdinal("StatusPembelian"))),
                Keterangan = reader.IsDBNull(reader.GetOrdinal("Keterangan")) ? null : reader.GetString(reader.GetOrdinal("Keterangan")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                CreatedBy = reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                CreatedByName = reader.IsDBNull(reader.GetOrdinal("CreatedByName")) ? null : reader.GetString(reader.GetOrdinal("CreatedByName"))
            };
        }

        // ── Soft Cancel (Karyawan – reverses stock, keeps record) ───────────
        public (bool Success, string Message) CancelPembelian(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                // 1. Check exists + current status
                string? no; string? status;
                using (var chk = new SqlCommand(
                    "SELECT NoPembelian, StatusPembelian FROM Pembelian WHERE IdPembelian=@id", conn, tx))
                {
                    chk.Parameters.AddWithValue("@id", id);
                    using var rdr = chk.ExecuteReader();
                    if (!rdr.Read()) return (false, "Data pembelian tidak ditemukan.");
                    no = rdr.GetString(0); status = rdr.GetString(1);
                }
                if (status == "Cancelled")
                    return (false, "Pembelian sudah dibatalkan sebelumnya.");

                // 2. Block if active return exists
                using (var rc = new SqlCommand(
                    "SELECT COUNT(*) FROM ReturnPembelian WHERE IdPembelian=@id AND StatusReturn<>'Rejected'", conn, tx))
                {
                    rc.Parameters.AddWithValue("@id", id);
                    if ((int)rc.ExecuteScalar()! > 0)
                        return (false, "Tidak dapat membatalkan: ada return aktif. Tolak return terlebih dahulu.");
                }

                // 3. Reverse sparepart stock (subtract what was added on purchase)
                var details = new List<(int IdSp, int Jml)>();
                using (var det = new SqlCommand(
                    "SELECT IdSparepart, Jumlah FROM DetailPembelian WHERE IdPembelian=@id", conn, tx))
                {
                    det.Parameters.AddWithValue("@id", id);
                    using var rdr = det.ExecuteReader();
                    while (rdr.Read()) details.Add((rdr.GetInt32(0), rdr.GetInt32(1)));
                }
                foreach (var (idSp, jml) in details)
                {
                    var sp = _sparepartRepo.GetById(idSp);
                    if (sp != null) _sparepartRepo.UpdateStok(idSp, Math.Max(0, sp.Stok - jml), tx);
                }

                // 4. Set status Cancelled
                using (var upd = new SqlCommand(
                    "UPDATE Pembelian SET StatusPembelian='Cancelled' WHERE IdPembelian=@id", conn, tx))
                {
                    upd.Parameters.AddWithValue("@id", id);
                    upd.ExecuteNonQuery();
                }
                tx.Commit();
                return (true, $"Pembelian {no} berhasil dibatalkan.");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                Logger.LogError("Error CancelPembelian", ex);
                return (false, $"Gagal membatalkan: {ex.Message}");
            }
        }

        // ── Hard Delete (Admin only – reverses stock, cascades details) ──────
        public (bool Success, string Message) DeletePembelian(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                // 1. Check exists
                object? raw;
                using (var chk = new SqlCommand("SELECT NoPembelian FROM Pembelian WHERE IdPembelian=@id", conn, tx))
                {
                    chk.Parameters.AddWithValue("@id", id);
                    raw = chk.ExecuteScalar();
                }
                if (raw == null) return (false, "Data pembelian tidak ditemukan.");
                string noPembelian = raw.ToString()!;

                // 2. Cascade delete related ReturnPembelian (detail first, then header)
                using (var drd = new SqlCommand(
                    "DELETE FROM DetailReturnPembelian WHERE IdReturnPembelian IN (SELECT IdReturnPembelian FROM ReturnPembelian WHERE IdPembelian=@id)", conn, tx))
                {
                    drd.Parameters.AddWithValue("@id", id);
                    drd.ExecuteNonQuery();
                }
                using (var drh = new SqlCommand("DELETE FROM ReturnPembelian WHERE IdPembelian=@id", conn, tx))
                {
                    drh.Parameters.AddWithValue("@id", id);
                    drh.ExecuteNonQuery();
                }

                // 3. Reverse sparepart stock (subtract qty that was added on purchase)
                using (var det = new SqlCommand(
                    "SELECT IdSparepart, Jumlah FROM DetailPembelian WHERE IdPembelian=@id", conn, tx))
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
                        _sparepartRepo.UpdateStok(idSP, Math.Max(0, currentStok - jml), tx);
                    }
                }

                // 4. Hard delete (DetailPembelian cascades automatically)
                using (var del = new SqlCommand("DELETE FROM Pembelian WHERE IdPembelian=@id", conn, tx))
                {
                    del.Parameters.AddWithValue("@id", id);
                    del.ExecuteNonQuery();
                }

                tx.Commit();
                return (true, $"Pembelian {noPembelian} berhasil dihapus permanen. Stok sparepart telah disesuaikan.");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                Logger.LogError("Error DeletePembelian", ex);
                return (false, $"Gagal menghapus pembelian: {ex.Message}");
            }
        }


        private DetailPembelian MapDetailFromReader(SqlDataReader reader)
        {
            return new DetailPembelian
            {
                IdDetailPembelian = reader.GetInt32(reader.GetOrdinal("IdDetailPembelian")),
                IdPembelian = reader.GetInt32(reader.GetOrdinal("IdPembelian")),
                IdSparepart = reader.GetInt32(reader.GetOrdinal("IdSparepart")),
                NamaSparepart = reader.GetString(reader.GetOrdinal("NamaSparepart")),
                Jumlah = reader.GetInt32(reader.GetOrdinal("Jumlah")),
                HargaBeli = reader.GetDecimal(reader.GetOrdinal("HargaBeli")),
                Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                Keterangan = reader.IsDBNull(reader.GetOrdinal("Keterangan")) ? null : reader.GetString(reader.GetOrdinal("Keterangan"))
            };
        }
    }
}
