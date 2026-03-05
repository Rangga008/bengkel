using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class ReturnPenjualanRepository
    {
        private readonly SparepartRepository _sparepartRepo;

        public ReturnPenjualanRepository()
        {
            _sparepartRepo = new SparepartRepository();
        }

        /// <summary>
        /// Buat Return Penjualan dengan SqlTransaction (ACID)
        /// Stok bertambah karena barang kembali dari customer
        /// </summary>
        public bool CreateReturn(ReturnPenjualan returnPenjualan, List<DetailReturnPenjualan> details)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert Return Header
                        string queryHeader = @"
                            INSERT INTO ReturnPenjualan (NoReturn, TanggalReturn, IdPenjualan, TotalReturn, StatusReturn, Alasan, CreatedAt, CreatedBy)
                            VALUES (@No, @Tanggal, @IdPenjualan, @Total, @Status, @Alasan, @CreatedAt, @CreatedBy);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int returnId;
                        using (var cmd = new SqlCommand(queryHeader, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@No", returnPenjualan.NoReturn);
                            cmd.Parameters.AddWithValue("@Tanggal", returnPenjualan.TanggalReturn);
                            cmd.Parameters.AddWithValue("@IdPenjualan", returnPenjualan.IdPenjualan);
                            cmd.Parameters.AddWithValue("@Total", returnPenjualan.TotalReturn);
                            cmd.Parameters.AddWithValue("@Status", returnPenjualan.StatusReturn.ToString());
                            cmd.Parameters.AddWithValue("@Alasan", (object?)returnPenjualan.Alasan ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@CreatedAt", returnPenjualan.CreatedAt);
                            cmd.Parameters.AddWithValue("@CreatedBy", returnPenjualan.CreatedBy);

                            returnId = (int)cmd.ExecuteScalar()!;
                            returnPenjualan.IdReturnPenjualan = returnId;
                        }

                        // 2. Insert Detail & Tambah Stok
                        string queryDetail = @"
                            INSERT INTO DetailReturnPenjualan (IdReturnPenjualan, IdDetailPenjualanSparepart, IdSparepart, NamaSparepart, JumlahReturn, HargaJual, Subtotal, Alasan)
                            VALUES (@IdReturn, @IdDetailPenjualan, @IdSparepart, @Nama, @Jumlah, @Harga, @Subtotal, @Alasan)";

                        foreach (var detail in details)
                        {
                            using (var cmd = new SqlCommand(queryDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@IdReturn", returnId);
                                cmd.Parameters.AddWithValue("@IdDetailPenjualan", detail.IdDetailPenjualanSparepart);
                                cmd.Parameters.AddWithValue("@IdSparepart", detail.IdSparepart);
                                cmd.Parameters.AddWithValue("@Nama", detail.NamaSparepart);
                                cmd.Parameters.AddWithValue("@Jumlah", detail.JumlahReturn);
                                cmd.Parameters.AddWithValue("@Harga", detail.HargaJual);
                                cmd.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                cmd.Parameters.AddWithValue("@Alasan", (object?)detail.Alasan ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }

                            // Tambah stok — read current stock WITHIN transaction to avoid deadlock
                            int currentStok;
                            using (var sc = new SqlCommand(
                                "SELECT Stok FROM Spareparts WHERE IdSparepart=@id", connection, transaction))
                            {
                                sc.Parameters.AddWithValue("@id", detail.IdSparepart);
                                currentStok = Convert.ToInt32(sc.ExecuteScalar() ?? 0);
                            }
                            _sparepartRepo.UpdateStok(detail.IdSparepart, currentStok + detail.JumlahReturn, transaction);
                        }

                        transaction.Commit();
                        Logger.LogInfo($"Return penjualan {returnPenjualan.NoReturn} created successfully");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError($"Error creating return penjualan {returnPenjualan.NoReturn}, rolled back", ex);
                        throw;
                    }
                }
            }
        }

        public List<ReturnPenjualan> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            var list = new List<ReturnPenjualan>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT r.*, p.NoPenjualan, u.NamaLengkap AS CreatedByName
                        FROM ReturnPenjualan r
                        LEFT JOIN Penjualan p ON r.IdPenjualan = p.IdPenjualan
                        LEFT JOIN Users u ON r.CreatedBy = u.IdUser
                        WHERE 1=1";

                    if (startDate.HasValue) query += " AND r.TanggalReturn >= @StartDate";
                    if (endDate.HasValue) query += " AND r.TanggalReturn <= @EndDate";
                    query += " ORDER BY r.TanggalReturn DESC";

                    using (var cmd = new SqlCommand(query, connection))
                    {
                        if (startDate.HasValue) cmd.Parameters.AddWithValue("@StartDate", startDate.Value);
                        if (endDate.HasValue) cmd.Parameters.AddWithValue("@EndDate", endDate.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read()) list.Add(MapFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting return penjualan list", ex);
                throw;
            }
            return list;
        }

        public List<DetailReturnPenjualan> GetDetails(int idReturn)
        {
            var details = new List<DetailReturnPenjualan>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM DetailReturnPenjualan WHERE IdReturnPenjualan = @Id";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idReturn);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                details.Add(new DetailReturnPenjualan
                                {
                                    IdDetailReturnPenjualan = reader.GetInt32(reader.GetOrdinal("IdDetailReturnPenjualan")),
                                    IdReturnPenjualan = reader.GetInt32(reader.GetOrdinal("IdReturnPenjualan")),
                                    IdDetailPenjualanSparepart = reader.GetInt32(reader.GetOrdinal("IdDetailPenjualanSparepart")),
                                    IdSparepart = reader.GetInt32(reader.GetOrdinal("IdSparepart")),
                                    NamaSparepart = reader.GetString(reader.GetOrdinal("NamaSparepart")),
                                    JumlahReturn = reader.GetInt32(reader.GetOrdinal("JumlahReturn")),
                                    HargaJual = reader.GetDecimal(reader.GetOrdinal("HargaJual")),
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    Alasan = reader.IsDBNull(reader.GetOrdinal("Alasan")) ? null : reader.GetString(reader.GetOrdinal("Alasan"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting detail return penjualan {idReturn}", ex);
                throw;
            }
            return details;
        }

        public string GenerateNoReturn()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT COUNT(*) FROM ReturnPenjualan 
                        WHERE CAST(TanggalReturn AS DATE) = CAST(GETDATE() AS DATE)";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        int count = (int)cmd.ExecuteScalar()!;
                        return $"RTJ-{DateTime.Now:yyyyMMdd}-{(count + 1):D3}";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error generating no return penjualan", ex);
                throw;
            }
        }

        public bool UpdateStatus(int id, ReturnStatus status)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    int? approvedBy = status != ReturnStatus.Pending ? SessionManager.CurrentUser?.IdUser : (int?)null;
                    string query = @"UPDATE ReturnPenjualan
                        SET StatusReturn = @Status,
                            ApprovedAt = @ApprovedAt,
                            ApprovedBy = @ApprovedBy
                        WHERE IdReturnPenjualan = @Id";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@Status", status.ToString());
                        cmd.Parameters.AddWithValue("@ApprovedAt", status != ReturnStatus.Pending ? (object)DateTime.Now : DBNull.Value);
                        cmd.Parameters.AddWithValue("@ApprovedBy", (object?)approvedBy ?? DBNull.Value);
                        int affected = cmd.ExecuteNonQuery();
                        Logger.LogInfo($"ReturnPenjualan {id} status updated to {status}");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error updating return penjualan status", ex);
                return false;
            }
        }

        // ── Hard Delete ───────────────────────────────────────────
        public bool Delete(int id)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                // Check exists
                using (var chk = new SqlCommand(
                    "SELECT COUNT(*) FROM ReturnPenjualan WHERE IdReturnPenjualan=@id", conn))
                {
                    chk.Parameters.AddWithValue("@id", id);
                    int count = (int)chk.ExecuteScalar();
                    if (count == 0) return false;
                }
                // Delete — DetailReturnPenjualan cascades
                using var cmd = new SqlCommand(
                    "DELETE FROM ReturnPenjualan WHERE IdReturnPenjualan=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error Delete ReturnPenjualan", ex);
                return false;
            }
        }

        private ReturnPenjualan MapFromReader(SqlDataReader reader)
        {
            return new ReturnPenjualan
            {
                IdReturnPenjualan = reader.GetInt32(reader.GetOrdinal("IdReturnPenjualan")),
                NoReturn = reader.GetString(reader.GetOrdinal("NoReturn")),
                TanggalReturn = reader.GetDateTime(reader.GetOrdinal("TanggalReturn")),
                IdPenjualan = reader.GetInt32(reader.GetOrdinal("IdPenjualan")),
                NoPenjualan = reader.IsDBNull(reader.GetOrdinal("NoPenjualan")) ? null : reader.GetString(reader.GetOrdinal("NoPenjualan")),
                TotalReturn = reader.GetDecimal(reader.GetOrdinal("TotalReturn")),
                StatusReturn = Enum.Parse<ReturnStatus>(reader.GetString(reader.GetOrdinal("StatusReturn"))),
                Alasan = reader.IsDBNull(reader.GetOrdinal("Alasan")) ? null : reader.GetString(reader.GetOrdinal("Alasan")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                CreatedBy = reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                CreatedByName = reader.IsDBNull(reader.GetOrdinal("CreatedByName")) ? null : reader.GetString(reader.GetOrdinal("CreatedByName"))
            };
        }
    }
}
