using bengkel.Helpers;
using bengkel.Models;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class ServiceRepository
    {
        public List<Service> GetAll(bool includeDeleted = false)
        {
            var services = new List<Service>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = includeDeleted 
                        ? "SELECT * FROM Services ORDER BY NamaService"
                        : "SELECT * FROM Services WHERE IsDeleted = 0 ORDER BY NamaService";
                    
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            services.Add(MapFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting services", ex);
                throw;
            }
            return services;
        }

        public Service? GetById(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Services WHERE IdService = @Id AND IsDeleted = 0";
                    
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
                Logger.LogError($"Error getting service {id}", ex);
                throw;
            }
            return null;
        }

        public bool Insert(Service service)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Duplicate check by code
                    using (var chk = new SqlCommand(
                        "SELECT COUNT(*) FROM Services WHERE KodeService=@Kode AND IsDeleted=0", connection))
                    {
                        chk.Parameters.AddWithValue("@Kode", service.KodeService);
                        if ((int)chk.ExecuteScalar()! > 0)
                            throw new InvalidOperationException($"Kode service '{service.KodeService}' sudah digunakan.");
                    }

                    string query = @"
                        INSERT INTO Services (KodeService, NamaService, Kategori, BiayaJasa, EstimasiWaktu, Keterangan, IsActive, CreatedAt, CreatedBy)
                        VALUES (@Kode, @Nama, @Kategori, @Biaya, @EstWaktu, @Keterangan, @IsActive, @CreatedAt, @CreatedBy);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Kode", service.KodeService);
                        command.Parameters.AddWithValue("@Nama", service.NamaService);
                        command.Parameters.AddWithValue("@Kategori", (object?)service.Kategori ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Biaya", service.BiayaJasa);
                        command.Parameters.AddWithValue("@EstWaktu", (object?)service.EstimasiWaktu ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Keterangan", (object?)service.Keterangan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", service.IsActive);
                        command.Parameters.AddWithValue("@CreatedAt", service.CreatedAt);
                        command.Parameters.AddWithValue("@CreatedBy", (object?)service.CreatedBy ?? DBNull.Value);
                        
                        service.IdService = (int)command.ExecuteScalar()!;
                        Logger.LogInfo($"Service {service.NamaService} created");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error inserting service {service.NamaService}", ex);
                throw;
            }
        }

        public bool Update(Service service)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Services 
                        SET NamaService = @Nama,
                            Kategori = @Kategori,
                            BiayaJasa = @Biaya,
                            EstimasiWaktu = @EstWaktu,
                            Keterangan = @Keterangan,
                            IsActive = @IsActive,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE IdService = @Id AND IsDeleted = 0";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", service.IdService);
                        command.Parameters.AddWithValue("@Nama", service.NamaService);
                        command.Parameters.AddWithValue("@Kategori", (object?)service.Kategori ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Biaya", service.BiayaJasa);
                        command.Parameters.AddWithValue("@EstWaktu", (object?)service.EstimasiWaktu ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Keterangan", (object?)service.Keterangan ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", service.IsActive);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@UpdatedBy", (object?)service.UpdatedBy ?? DBNull.Value);
                        
                        int affected = command.ExecuteNonQuery();
                        Logger.LogInfo($"Service {service.NamaService} updated");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating service {service.IdService}", ex);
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
                        UPDATE Services 
                        SET IsDeleted = 1,
                            IsActive = 0,
                            DeletedAt = @DeletedAt,
                            DeletedBy = @DeletedBy
                        WHERE IdService = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@DeletedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                        
                        int affected = command.ExecuteNonQuery();
                        Logger.LogInfo($"Service {id} soft deleted");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error soft deleting service {id}", ex);
                throw;
            }
        }

        public List<Service> Search(string keyword)
        {
            var services = new List<Service>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM Services 
                        WHERE IsDeleted = 0 
                        AND (KodeService LIKE @Keyword OR NamaService LIKE @Keyword OR Kategori LIKE @Keyword)
                        ORDER BY NamaService";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                services.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error searching services with keyword {keyword}", ex);
                throw;
            }
            return services;
        }

        private Service MapFromReader(SqlDataReader reader)
        {
            return new Service
            {
                IdService = reader.GetInt32(reader.GetOrdinal("IdService")),
                KodeService = reader.GetString(reader.GetOrdinal("KodeService")),
                NamaService = reader.GetString(reader.GetOrdinal("NamaService")),
                Kategori = reader.IsDBNull(reader.GetOrdinal("Kategori")) ? null : reader.GetString(reader.GetOrdinal("Kategori")),
                BiayaJasa = reader.GetDecimal(reader.GetOrdinal("BiayaJasa")),
                EstimasiWaktu = reader.IsDBNull(reader.GetOrdinal("EstimasiWaktu")) ? null : reader.GetInt32(reader.GetOrdinal("EstimasiWaktu")),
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
