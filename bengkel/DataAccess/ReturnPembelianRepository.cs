using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class ReturnPembelianRepository
    {
        private readonly SparepartRepository _sparepartRepo;

        public ReturnPembelianRepository()
        {
            _sparepartRepo = new SparepartRepository();
        }

        /// <summary>
        /// Buat Return Pembelian dengan SqlTransaction (ACID)
        /// Stok berkurang karena barang dikembalikan ke supplier
        /// </summary>
        public bool CreateReturn(ReturnPembelian returnPembelian, List<DetailReturnPembelian> details)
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
                            INSERT INTO ReturnPembelian (NoReturn, TanggalReturn, IdPembelian, TotalReturn, StatusReturn, Alasan, CreatedAt, CreatedBy)
                            VALUES (@No, @Tanggal, @IdPembelian, @Total, @Status, @Alasan, @CreatedAt, @CreatedBy);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int returnId;
                        using (var cmd = new SqlCommand(queryHeader, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@No", returnPembelian.NoReturn);
                            cmd.Parameters.AddWithValue("@Tanggal", returnPembelian.TanggalReturn);
                            cmd.Parameters.AddWithValue("@IdPembelian", returnPembelian.IdPembelian);
                            cmd.Parameters.AddWithValue("@Total", returnPembelian.TotalReturn);
                            cmd.Parameters.AddWithValue("@Status", returnPembelian.StatusReturn.ToString());
                            cmd.Parameters.AddWithValue("@Alasan", (object?)returnPembelian.Alasan ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@CreatedAt", returnPembelian.CreatedAt);
                            cmd.Parameters.AddWithValue("@CreatedBy", returnPembelian.CreatedBy);

                            returnId = (int)cmd.ExecuteScalar()!;
                            returnPembelian.IdReturnPembelian = returnId;
                        }

                        // 2. Insert Detail & Kurangi Stok
                        string queryDetail = @"
                            INSERT INTO DetailReturnPembelian (IdReturnPembelian, IdDetailPembelian, IdSparepart, NamaSparepart, JumlahReturn, HargaBeli, Subtotal, Alasan)
                            VALUES (@IdReturn, @IdDetailPembelian, @IdSparepart, @Nama, @Jumlah, @Harga, @Subtotal, @Alasan)";

                        foreach (var detail in details)
                        {
                            using (var cmd = new SqlCommand(queryDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@IdReturn", returnId);
                                cmd.Parameters.AddWithValue("@IdDetailPembelian", detail.IdDetailPembelian);
                                cmd.Parameters.AddWithValue("@IdSparepart", detail.IdSparepart);
                                cmd.Parameters.AddWithValue("@Nama", detail.NamaSparepart);
                                cmd.Parameters.AddWithValue("@Jumlah", detail.JumlahReturn);
                                cmd.Parameters.AddWithValue("@Harga", detail.HargaBeli);
                                cmd.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                cmd.Parameters.AddWithValue("@Alasan", (object?)detail.Alasan ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }

                            // Kurangi stok — read current stock WITHIN transaction to avoid deadlock
                            int currentStok;
                            using (var sc = new SqlCommand(
                                "SELECT Stok FROM Spareparts WHERE IdSparepart=@id", connection, transaction))
                            {
                                sc.Parameters.AddWithValue("@id", detail.IdSparepart);
                                currentStok = Convert.ToInt32(sc.ExecuteScalar() ?? 0);
                            }
                            int newStok = currentStok - detail.JumlahReturn;
                            if (newStok < 0)
                                throw new Exception($"Stok {detail.NamaSparepart} tidak mencukupi. Stok: {currentStok}, Return: {detail.JumlahReturn}");
                            _sparepartRepo.UpdateStok(detail.IdSparepart, newStok, transaction);
                        }

                        transaction.Commit();
                        Logger.LogInfo($"Return pembelian {returnPembelian.NoReturn} created successfully");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError($"Error creating return pembelian {returnPembelian.NoReturn}, rolled back", ex);
                        throw;
                    }
                }
            }
        }

        public List<ReturnPembelian> GetAll(DateTime? startDate = null, DateTime? endDate = null)
        {
            var list = new List<ReturnPembelian>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT r.*, p.NoPembelian, u.NamaLengkap AS CreatedByName
                        FROM ReturnPembelian r
                        LEFT JOIN Pembelian p ON r.IdPembelian = p.IdPembelian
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
                Logger.LogError("Error getting return pembelian list", ex);
                throw;
            }
            return list;
        }

        public List<DetailReturnPembelian> GetDetails(int idReturn)
        {
            var details = new List<DetailReturnPembelian>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM DetailReturnPembelian WHERE IdReturnPembelian = @Id";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idReturn);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                details.Add(new DetailReturnPembelian
                                {
                                    IdDetailReturnPembelian = reader.GetInt32(reader.GetOrdinal("IdDetailReturnPembelian")),
                                    IdReturnPembelian = reader.GetInt32(reader.GetOrdinal("IdReturnPembelian")),
                                    IdDetailPembelian = reader.GetInt32(reader.GetOrdinal("IdDetailPembelian")),
                                    IdSparepart = reader.GetInt32(reader.GetOrdinal("IdSparepart")),
                                    NamaSparepart = reader.GetString(reader.GetOrdinal("NamaSparepart")),
                                    JumlahReturn = reader.GetInt32(reader.GetOrdinal("JumlahReturn")),
                                    HargaBeli = reader.GetDecimal(reader.GetOrdinal("HargaBeli")),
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
                Logger.LogError($"Error getting detail return pembelian {idReturn}", ex);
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
                        SELECT COUNT(*) FROM ReturnPembelian 
                        WHERE CAST(TanggalReturn AS DATE) = CAST(GETDATE() AS DATE)";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        int count = (int)cmd.ExecuteScalar()!;
                        return $"RTB-{DateTime.Now:yyyyMMdd}-{(count + 1):D3}";
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error generating no return pembelian", ex);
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
                    string query = @"UPDATE ReturnPembelian
                        SET StatusReturn = @Status,
                            ApprovedAt = @ApprovedAt,
                            ApprovedBy = @ApprovedBy
                        WHERE IdReturnPembelian = @Id";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@Status", status.ToString());
                        cmd.Parameters.AddWithValue("@ApprovedAt", status != ReturnStatus.Pending ? (object)DateTime.Now : DBNull.Value);
                        cmd.Parameters.AddWithValue("@ApprovedBy", (object?)approvedBy ?? DBNull.Value);
                        int affected = cmd.ExecuteNonQuery();
                        Logger.LogInfo($"ReturnPembelian {id} status updated to {status}");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error updating return pembelian status", ex);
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
                    "SELECT COUNT(*) FROM ReturnPembelian WHERE IdReturnPembelian=@id", conn))
                {
                    chk.Parameters.AddWithValue("@id", id);
                    int count = (int)chk.ExecuteScalar();
                    if (count == 0) return false;
                }
                // Delete — DetailReturnPembelian cascades
                using var cmd = new SqlCommand(
                    "DELETE FROM ReturnPembelian WHERE IdReturnPembelian=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError("Error Delete ReturnPembelian", ex);
                return false;
            }
        }

        private ReturnPembelian MapFromReader(SqlDataReader reader)
        {
            return new ReturnPembelian
            {
                IdReturnPembelian = reader.GetInt32(reader.GetOrdinal("IdReturnPembelian")),
                NoReturn = reader.GetString(reader.GetOrdinal("NoReturn")),
                TanggalReturn = reader.GetDateTime(reader.GetOrdinal("TanggalReturn")),
                IdPembelian = reader.GetInt32(reader.GetOrdinal("IdPembelian")),
                NoPembelian = reader.IsDBNull(reader.GetOrdinal("NoPembelian")) ? null : reader.GetString(reader.GetOrdinal("NoPembelian")),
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
