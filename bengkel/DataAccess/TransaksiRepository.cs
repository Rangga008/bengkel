using System.Data;
using System.Data.SqlClient;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.DataAccess
{
    public class TransaksiRepository
    {
        public bool Insert(Transaksi transaksi, List<DetailTransaksi> details)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Insert transaksi header
                        string queryHeader = @"INSERT INTO Transaksi (NoTransaksi, TanggalTransaksi, UserId, TotalHarga, TotalProfit, Keterangan) 
                                             OUTPUT INSERTED.Id
                                             VALUES (@NoTransaksi, @TanggalTransaksi, @UserId, @TotalHarga, @TotalProfit, @Keterangan)";
                        
                        int transaksiId;
                        using (var command = new SqlCommand(queryHeader, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@NoTransaksi", transaksi.NoTransaksi);
                            command.Parameters.AddWithValue("@TanggalTransaksi", transaksi.TanggalTransaksi);
                            command.Parameters.AddWithValue("@UserId", transaksi.UserId);
                            command.Parameters.AddWithValue("@TotalHarga", transaksi.TotalHarga);
                            command.Parameters.AddWithValue("@TotalProfit", transaksi.TotalProfit);
                            command.Parameters.AddWithValue("@Keterangan", (object?)transaksi.Keterangan ?? DBNull.Value);
                            
                            transaksiId = (int)command.ExecuteScalar();
                        }

                        // Insert detail transaksi dan update stok
                        string queryDetail = @"INSERT INTO DetailTransaksi (TransaksiId, BarangId, NamaBarang, Jumlah, HargaBeli, HargaJual, Subtotal, Profit) 
                                             VALUES (@TransaksiId, @BarangId, @NamaBarang, @Jumlah, @HargaBeli, @HargaJual, @Subtotal, @Profit)";
                        
                        string queryUpdateStok = "UPDATE Barang SET Stok = Stok - @Jumlah WHERE Id = @BarangId";
                        
                        foreach (var detail in details)
                        {
                            // Insert detail
                            using (var command = new SqlCommand(queryDetail, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@TransaksiId", transaksiId);
                                command.Parameters.AddWithValue("@BarangId", detail.BarangId);
                                command.Parameters.AddWithValue("@NamaBarang", detail.NamaBarang);
                                command.Parameters.AddWithValue("@Jumlah", detail.Jumlah);
                                command.Parameters.AddWithValue("@HargaBeli", detail.HargaBeli);
                                command.Parameters.AddWithValue("@HargaJual", detail.HargaJual);
                                command.Parameters.AddWithValue("@Subtotal", detail.Subtotal);
                                command.Parameters.AddWithValue("@Profit", detail.Profit);
                                command.ExecuteNonQuery();
                            }
                            
                            // Update stok
                            using (var command = new SqlCommand(queryUpdateStok, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@Jumlah", detail.Jumlah);
                                command.Parameters.AddWithValue("@BarangId", detail.BarangId);
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        Logger.LogInfo($"Transaksi berhasil: {transaksi.NoTransaksi}");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError($"Error inserting transaksi: {transaksi.NoTransaksi}", ex);
                        throw;
                    }
                }
            }
        }

        public List<Transaksi> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            var transaksis = new List<Transaksi>();
            
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT Id, NoTransaksi, TanggalTransaksi, UserId, TotalHarga, TotalProfit, Keterangan 
                                   FROM Transaksi 
                                   WHERE TanggalTransaksi >= @StartDate AND TanggalTransaksi < @EndDate
                                   ORDER BY TanggalTransaksi DESC";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StartDate", startDate);
                        command.Parameters.AddWithValue("@EndDate", endDate.AddDays(1));
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                transaksis.Add(new Transaksi
                                {
                                    Id = reader.GetInt32(0),
                                    NoTransaksi = reader.GetString(1),
                                    TanggalTransaksi = reader.GetDateTime(2),
                                    UserId = reader.GetInt32(3),
                                    TotalHarga = reader.GetDecimal(4),
                                    TotalProfit = reader.GetDecimal(5),
                                    Keterangan = reader.IsDBNull(6) ? null : reader.GetString(6)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting transaksi by date range", ex);
                throw;
            }
            
            return transaksis;
        }

        public List<DetailTransaksi> GetDetailByTransaksiId(int transaksiId)
        {
            var details = new List<DetailTransaksi>();
            
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT Id, TransaksiId, BarangId, NamaBarang, Jumlah, HargaBeli, HargaJual, Subtotal, Profit 
                                   FROM DetailTransaksi 
                                   WHERE TransaksiId = @TransaksiId";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TransaksiId", transaksiId);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                details.Add(new DetailTransaksi
                                {
                                    Id = reader.GetInt32(0),
                                    TransaksiId = reader.GetInt32(1),
                                    BarangId = reader.GetInt32(2),
                                    NamaBarang = reader.GetString(3),
                                    Jumlah = reader.GetInt32(4),
                                    HargaBeli = reader.GetDecimal(5),
                                    HargaJual = reader.GetDecimal(6),
                                    Subtotal = reader.GetDecimal(7),
                                    Profit = reader.GetDecimal(8)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting detail transaksi: {transaksiId}", ex);
                throw;
            }
            
            return details;
        }

        public string GenerateNoTransaksi()
        {
            return $"TRX{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}
