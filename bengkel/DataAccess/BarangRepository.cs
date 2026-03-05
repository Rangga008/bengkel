using System.Data.SqlClient;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.DataAccess
{
    public class BarangRepository
    {
        public List<Barang> GetAll()
        {
            var barangs = new List<Barang>();
            
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT Id, KodeBarang, NamaBarang, HargaBeli, HargaJual, Stok, Satuan, Kategori, CreatedAt, UpdatedAt FROM Barang ORDER BY NamaBarang";
                    
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            barangs.Add(new Barang
                            {
                                Id = reader.GetInt32(0),
                                KodeBarang = reader.GetString(1),
                                NamaBarang = reader.GetString(2),
                                HargaBeli = reader.GetDecimal(3),
                                HargaJual = reader.GetDecimal(4),
                                Stok = reader.GetInt32(5),
                                Satuan = reader.IsDBNull(6) ? null : reader.GetString(6),
                                Kategori = reader.IsDBNull(7) ? null : reader.GetString(7),
                                CreatedAt = reader.GetDateTime(8),
                                UpdatedAt = reader.IsDBNull(9) ? null : reader.GetDateTime(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting all barang", ex);
                throw;
            }
            
            return barangs;
        }

        public Barang? GetById(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT Id, KodeBarang, NamaBarang, HargaBeli, HargaJual, Stok, Satuan, Kategori, CreatedAt, UpdatedAt FROM Barang WHERE Id = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Barang
                                {
                                    Id = reader.GetInt32(0),
                                    KodeBarang = reader.GetString(1),
                                    NamaBarang = reader.GetString(2),
                                    HargaBeli = reader.GetDecimal(3),
                                    HargaJual = reader.GetDecimal(4),
                                    Stok = reader.GetInt32(5),
                                    Satuan = reader.IsDBNull(6) ? null : reader.GetString(6),
                                    Kategori = reader.IsDBNull(7) ? null : reader.GetString(7),
                                    CreatedAt = reader.GetDateTime(8),
                                    UpdatedAt = reader.IsDBNull(9) ? null : reader.GetDateTime(9)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting barang by id: {id}", ex);
                throw;
            }
            
            return null;
        }

        public List<Barang> Search(string keyword)
        {
            var barangs = new List<Barang>();
            
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT Id, KodeBarang, NamaBarang, HargaBeli, HargaJual, Stok, Satuan, Kategori, CreatedAt, UpdatedAt 
                                   FROM Barang 
                                   WHERE NamaBarang LIKE @Keyword OR KodeBarang LIKE @Keyword
                                   ORDER BY NamaBarang";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                barangs.Add(new Barang
                                {
                                    Id = reader.GetInt32(0),
                                    KodeBarang = reader.GetString(1),
                                    NamaBarang = reader.GetString(2),
                                    HargaBeli = reader.GetDecimal(3),
                                    HargaJual = reader.GetDecimal(4),
                                    Stok = reader.GetInt32(5),
                                    Satuan = reader.IsDBNull(6) ? null : reader.GetString(6),
                                    Kategori = reader.IsDBNull(7) ? null : reader.GetString(7),
                                    CreatedAt = reader.GetDateTime(8),
                                    UpdatedAt = reader.IsDBNull(9) ? null : reader.GetDateTime(9)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error searching barang: {keyword}", ex);
                throw;
            }
            
            return barangs;
        }

        public bool Insert(Barang barang)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO Barang (KodeBarang, NamaBarang, HargaBeli, HargaJual, Stok, Satuan, Kategori, CreatedAt) 
                                   VALUES (@KodeBarang, @NamaBarang, @HargaBeli, @HargaJual, @Stok, @Satuan, @Kategori, @CreatedAt)";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@KodeBarang", barang.KodeBarang);
                        command.Parameters.AddWithValue("@NamaBarang", barang.NamaBarang);
                        command.Parameters.AddWithValue("@HargaBeli", barang.HargaBeli);
                        command.Parameters.AddWithValue("@HargaJual", barang.HargaJual);
                        command.Parameters.AddWithValue("@Stok", barang.Stok);
                        command.Parameters.AddWithValue("@Satuan", (object?)barang.Satuan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Kategori", (object?)barang.Kategori ?? DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                        
                        int result = command.ExecuteNonQuery();
                        Logger.LogInfo($"Barang baru ditambahkan: {barang.NamaBarang}");
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error inserting barang: {barang.NamaBarang}", ex);
                throw;
            }
        }

        public bool Update(Barang barang)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE Barang SET 
                                   KodeBarang = @KodeBarang, 
                                   NamaBarang = @NamaBarang, 
                                   HargaBeli = @HargaBeli, 
                                   HargaJual = @HargaJual, 
                                   Stok = @Stok, 
                                   Satuan = @Satuan, 
                                   Kategori = @Kategori, 
                                   UpdatedAt = @UpdatedAt 
                                   WHERE Id = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", barang.Id);
                        command.Parameters.AddWithValue("@KodeBarang", barang.KodeBarang);
                        command.Parameters.AddWithValue("@NamaBarang", barang.NamaBarang);
                        command.Parameters.AddWithValue("@HargaBeli", barang.HargaBeli);
                        command.Parameters.AddWithValue("@HargaJual", barang.HargaJual);
                        command.Parameters.AddWithValue("@Stok", barang.Stok);
                        command.Parameters.AddWithValue("@Satuan", (object?)barang.Satuan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Kategori", (object?)barang.Kategori ?? DBNull.Value);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        
                        int result = command.ExecuteNonQuery();
                        Logger.LogInfo($"Barang diupdate: {barang.NamaBarang}");
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating barang: {barang.NamaBarang}", ex);
                throw;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Barang WHERE Id = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        
                        int result = command.ExecuteNonQuery();
                        Logger.LogInfo($"Barang dihapus: ID {id}");
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error deleting barang: {id}", ex);
                throw;
            }
        }

        public bool UpdateStock(int barangId, int newStock)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Barang SET Stok = @Stok, UpdatedAt = @UpdatedAt WHERE Id = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", barangId);
                        command.Parameters.AddWithValue("@Stok", newStock);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating stock barang: {barangId}", ex);
                throw;
            }
        }
    }
}
