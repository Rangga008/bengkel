using bengkel.Helpers;
using bengkel.Models;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class SparepartRepository
    {
        public List<Sparepart> GetAll(bool includeDeleted = false)
        {
            var spareparts = new List<Sparepart>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = includeDeleted 
                        ? "SELECT * FROM Spareparts ORDER BY NamaSparepart"
                        : "SELECT * FROM Spareparts WHERE IsDeleted = 0 ORDER BY NamaSparepart";
                    
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            spareparts.Add(MapFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting spareparts", ex);
                throw;
            }
            return spareparts;
        }

        public Sparepart? GetById(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Spareparts WHERE IdSparepart = @Id AND IsDeleted = 0";
                    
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
                Logger.LogError($"Error getting sparepart {id}", ex);
                throw;
            }
            return null;
        }

        public Sparepart? GetByKode(string kode)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Spareparts WHERE KodeSparepart = @Kode AND IsDeleted = 0";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Kode", kode);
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
                Logger.LogError($"Error getting sparepart by kode {kode}", ex);
                throw;
            }
            return null;
        }

        public List<Sparepart> GetLowStock()
        {
            var spareparts = new List<Sparepart>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Spareparts WHERE Stok <= MinimumStok AND IsDeleted = 0 AND IsActive = 1 ORDER BY Stok";
                    
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            spareparts.Add(MapFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting low stock spareparts", ex);
                throw;
            }
            return spareparts;
        }

        public bool Insert(Sparepart sparepart)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Duplicate check by code
                    using (var chk = new SqlCommand(
                        "SELECT COUNT(*) FROM Spareparts WHERE KodeSparepart=@Kode AND IsDeleted=0", connection))
                    {
                        chk.Parameters.AddWithValue("@Kode", sparepart.KodeSparepart);
                        if ((int)chk.ExecuteScalar()! > 0)
                            throw new InvalidOperationException($"Kode sparepart '{sparepart.KodeSparepart}' sudah digunakan.");
                    }

                    string query = @"
                        INSERT INTO Spareparts (KodeSparepart, NamaSparepart, Kategori, HargaBeli, HargaJual, Stok, MinimumStok, Satuan, Lokasi, Keterangan, IsActive, CreatedAt, CreatedBy)
                        VALUES (@Kode, @Nama, @Kategori, @HargaBeli, @HargaJual, @Stok, @MinStok, @Satuan, @Lokasi, @Keterangan, @IsActive, @CreatedAt, @CreatedBy);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Kode", sparepart.KodeSparepart);
                        command.Parameters.AddWithValue("@Nama", sparepart.NamaSparepart);
                        command.Parameters.AddWithValue("@Kategori", (object?)sparepart.Kategori ?? DBNull.Value);
                        command.Parameters.AddWithValue("@HargaBeli", sparepart.HargaBeli);
                        command.Parameters.AddWithValue("@HargaJual", sparepart.HargaJual);
                        command.Parameters.AddWithValue("@Stok", sparepart.Stok);
                        command.Parameters.AddWithValue("@MinStok", sparepart.MinimumStok);
                        command.Parameters.AddWithValue("@Satuan", (object?)sparepart.Satuan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Lokasi", (object?)sparepart.Lokasi ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Keterangan", (object?)sparepart.Keterangan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", sparepart.IsActive);
                        command.Parameters.AddWithValue("@CreatedAt", sparepart.CreatedAt);
                        command.Parameters.AddWithValue("@CreatedBy", (object?)sparepart.CreatedBy ?? DBNull.Value);
                        
                        sparepart.IdSparepart = (int)command.ExecuteScalar()!;
                        Logger.LogInfo($"Sparepart {sparepart.NamaSparepart} created");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error inserting sparepart {sparepart.NamaSparepart}", ex);
                throw;
            }
        }

        public bool Update(Sparepart sparepart)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Spareparts 
                        SET NamaSparepart = @Nama,
                            Kategori = @Kategori,
                            HargaBeli = @HargaBeli,
                            HargaJual = @HargaJual,
                            Stok = @Stok,
                            MinimumStok = @MinStok,
                            Satuan = @Satuan,
                            Lokasi = @Lokasi,
                            Keterangan = @Keterangan,
                            IsActive = @IsActive,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE IdSparepart = @Id AND IsDeleted = 0";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", sparepart.IdSparepart);
                        command.Parameters.AddWithValue("@Nama", sparepart.NamaSparepart);
                        command.Parameters.AddWithValue("@Kategori", (object?)sparepart.Kategori ?? DBNull.Value);
                        command.Parameters.AddWithValue("@HargaBeli", sparepart.HargaBeli);
                        command.Parameters.AddWithValue("@HargaJual", sparepart.HargaJual);
                        command.Parameters.AddWithValue("@Stok", sparepart.Stok);
                        command.Parameters.AddWithValue("@MinStok", sparepart.MinimumStok);
                        command.Parameters.AddWithValue("@Satuan", (object?)sparepart.Satuan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Lokasi", (object?)sparepart.Lokasi ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Keterangan", (object?)sparepart.Keterangan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", sparepart.IsActive);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@UpdatedBy", (object?)sparepart.UpdatedBy ?? DBNull.Value);
                        
                        int affected = command.ExecuteNonQuery();
                        Logger.LogInfo($"Sparepart {sparepart.NamaSparepart} updated");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating sparepart {sparepart.IdSparepart}", ex);
                throw;
            }
        }

        public bool UpdateStok(int id, int newStok, SqlTransaction? transaction = null)
        {
            try
            {
                SqlConnection? connection = null;
                bool shouldCloseConnection = false;

                if (transaction != null)
                {
                    connection = transaction.Connection;
                }
                else
                {
                    connection = DatabaseHelper.GetConnection();
                    connection.Open();
                    shouldCloseConnection = true;
                }

                try
                {
                    string query = "UPDATE Spareparts SET Stok = @Stok WHERE IdSparepart = @Id";
                    
                    using (var command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@Stok", newStok);
                        
                        int affected = command.ExecuteNonQuery();
                        return affected > 0;
                    }
                }
                finally
                {
                    if (shouldCloseConnection)
                    {
                        connection?.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating stok sparepart {id}", ex);
                throw;
            }
        }

        public bool SoftDelete(int id, int? deletedBy = null)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Spareparts 
                        SET IsDeleted = 1,
                            IsActive = 0,
                            DeletedAt = @DeletedAt,
                            DeletedBy = @DeletedBy
                        WHERE IdSparepart = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@DeletedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                        
                        int affected = command.ExecuteNonQuery();
                        Logger.LogInfo($"Sparepart {id} soft deleted");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error soft deleting sparepart {id}", ex);
                throw;
            }
        }

        public List<Sparepart> Search(string keyword)
        {
            var spareparts = new List<Sparepart>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM Spareparts 
                        WHERE IsDeleted = 0 
                        AND (KodeSparepart LIKE @Keyword OR NamaSparepart LIKE @Keyword)
                        ORDER BY NamaSparepart";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                spareparts.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error searching spareparts with keyword {keyword}", ex);
                throw;
            }
            return spareparts;
        }

        private Sparepart MapFromReader(SqlDataReader reader)
        {
            return new Sparepart
            {
                IdSparepart = reader.GetInt32(reader.GetOrdinal("IdSparepart")),
                KodeSparepart = reader.GetString(reader.GetOrdinal("KodeSparepart")),
                NamaSparepart = reader.GetString(reader.GetOrdinal("NamaSparepart")),
                Kategori = reader.IsDBNull(reader.GetOrdinal("Kategori")) ? null : reader.GetString(reader.GetOrdinal("Kategori")),
                HargaBeli = reader.GetDecimal(reader.GetOrdinal("HargaBeli")),
                HargaJual = reader.GetDecimal(reader.GetOrdinal("HargaJual")),
                Stok = reader.GetInt32(reader.GetOrdinal("Stok")),
                MinimumStok = reader.GetInt32(reader.GetOrdinal("MinimumStok")),
                Satuan = reader.IsDBNull(reader.GetOrdinal("Satuan")) ? null : reader.GetString(reader.GetOrdinal("Satuan")),
                Lokasi = reader.IsDBNull(reader.GetOrdinal("Lokasi")) ? null : reader.GetString(reader.GetOrdinal("Lokasi")),
                Keterangan = reader.IsDBNull(reader.GetOrdinal("Keterangan")) ? null : reader.GetString(reader.GetOrdinal("Keterangan")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetInt32(reader.GetOrdinal("UpdatedBy")),
                DeletedAt = reader.IsDBNull(reader.GetOrdinal("DeletedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("DeletedAt")),
                DeletedBy = reader.IsDBNull(reader.GetOrdinal("DeletedBy")) ? null : reader.GetInt32(reader.GetOrdinal("DeletedBy"))
            };
        }
    }
}
