using System.Data.SqlClient;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.DataAccess
{
    public class BarangMasukRepository
    {
        public bool Insert(BarangMasuk barangMasuk)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Insert barang masuk
                        string query = @"INSERT INTO BarangMasuk (BarangId, NamaBarang, Jumlah, Supplier, TanggalMasuk, UserId, Keterangan) 
                                       VALUES (@BarangId, @NamaBarang, @Jumlah, @Supplier, @TanggalMasuk, @UserId, @Keterangan)";
                        
                        using (var command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@BarangId", barangMasuk.BarangId);
                            command.Parameters.AddWithValue("@NamaBarang", barangMasuk.NamaBarang);
                            command.Parameters.AddWithValue("@Jumlah", barangMasuk.Jumlah);
                            command.Parameters.AddWithValue("@Supplier", (object?)barangMasuk.Supplier ?? DBNull.Value);
                            command.Parameters.AddWithValue("@TanggalMasuk", barangMasuk.TanggalMasuk);
                            command.Parameters.AddWithValue("@UserId", barangMasuk.UserId);
                            command.Parameters.AddWithValue("@Keterangan", (object?)barangMasuk.Keterangan ?? DBNull.Value);
                            command.ExecuteNonQuery();
                        }

                        // Update stok
                        string queryUpdateStok = "UPDATE Barang SET Stok = Stok + @Jumlah, UpdatedAt = @UpdatedAt WHERE Id = @BarangId";
                        using (var command = new SqlCommand(queryUpdateStok, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Jumlah", barangMasuk.Jumlah);
                            command.Parameters.AddWithValue("@BarangId", barangMasuk.BarangId);
                            command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        Logger.LogInfo($"Barang masuk berhasil: {barangMasuk.NamaBarang} ({barangMasuk.Jumlah})");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError($"Error inserting barang masuk: {barangMasuk.NamaBarang}", ex);
                        throw;
                    }
                }
            }
        }

        public List<BarangMasuk> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            var barangMasuks = new List<BarangMasuk>();
            
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT Id, BarangId, NamaBarang, Jumlah, Supplier, TanggalMasuk, UserId, Keterangan 
                                   FROM BarangMasuk 
                                   WHERE TanggalMasuk >= @StartDate AND TanggalMasuk < @EndDate
                                   ORDER BY TanggalMasuk DESC";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StartDate", startDate);
                        command.Parameters.AddWithValue("@EndDate", endDate.AddDays(1));
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                barangMasuks.Add(new BarangMasuk
                                {
                                    Id = reader.GetInt32(0),
                                    BarangId = reader.GetInt32(1),
                                    NamaBarang = reader.GetString(2),
                                    Jumlah = reader.GetInt32(3),
                                    Supplier = reader.IsDBNull(4) ? null : reader.GetString(4),
                                    TanggalMasuk = reader.GetDateTime(5),
                                    UserId = reader.GetInt32(6),
                                    Keterangan = reader.IsDBNull(7) ? null : reader.GetString(7)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting barang masuk by date range", ex);
                throw;
            }
            
            return barangMasuks;
        }
    }
}
