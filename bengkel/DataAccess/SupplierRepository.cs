using bengkel.Helpers;
using bengkel.Models;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class SupplierRepository
    {
        public List<Supplier> GetAll(bool includeDeleted = false)
        {
            var suppliers = new List<Supplier>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = includeDeleted 
                        ? "SELECT * FROM Suppliers ORDER BY NamaSupplier"
                        : "SELECT * FROM Suppliers WHERE IsDeleted = 0 ORDER BY NamaSupplier";
                    
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suppliers.Add(MapFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting suppliers", ex);
                throw;
            }
            return suppliers;
        }

        public Supplier? GetById(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Suppliers WHERE IdSupplier = @Id AND IsDeleted = 0";
                    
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
                Logger.LogError($"Error getting supplier {id}", ex);
                throw;
            }
            return null;
        }

        public Supplier? GetByKode(string kode)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Suppliers WHERE KodeSupplier = @Kode AND IsDeleted = 0";
                    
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
                Logger.LogError($"Error getting supplier by kode {kode}", ex);
                throw;
            }
            return null;
        }

        public bool Insert(Supplier supplier)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Duplicate check by code
                    using (var chk = new SqlCommand(
                        "SELECT COUNT(*) FROM Suppliers WHERE KodeSupplier=@Kode AND IsDeleted=0", connection))
                    {
                        chk.Parameters.AddWithValue("@Kode", supplier.KodeSupplier);
                        if ((int)chk.ExecuteScalar()! > 0)
                            throw new InvalidOperationException($"Kode supplier '{supplier.KodeSupplier}' sudah digunakan.");
                    }

                    string query = @"
                        INSERT INTO Suppliers (KodeSupplier, NamaSupplier, Alamat, Telepon, Email, ContactPerson, IsActive, CreatedAt, CreatedBy)
                        VALUES (@Kode, @Nama, @Alamat, @Telepon, @Email, @ContactPerson, @IsActive, @CreatedAt, @CreatedBy);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Kode", supplier.KodeSupplier);
                        command.Parameters.AddWithValue("@Nama", supplier.NamaSupplier);
                        command.Parameters.AddWithValue("@Alamat", (object?)supplier.Alamat ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Telepon", (object?)supplier.Telepon ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Email", (object?)supplier.Email ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ContactPerson", (object?)supplier.ContactPerson ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", supplier.IsActive);
                        command.Parameters.AddWithValue("@CreatedAt", supplier.CreatedAt);
                        command.Parameters.AddWithValue("@CreatedBy", (object?)supplier.CreatedBy ?? DBNull.Value);
                        
                        supplier.IdSupplier = (int)command.ExecuteScalar()!;
                        Logger.LogInfo($"Supplier {supplier.NamaSupplier} created");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error inserting supplier {supplier.NamaSupplier}", ex);
                throw;
            }
        }

        public bool Update(Supplier supplier)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Suppliers 
                        SET NamaSupplier = @Nama,
                            Alamat = @Alamat,
                            Telepon = @Telepon,
                            Email = @Email,
                            ContactPerson = @ContactPerson,
                            IsActive = @IsActive,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE IdSupplier = @Id AND IsDeleted = 0";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", supplier.IdSupplier);
                        command.Parameters.AddWithValue("@Nama", supplier.NamaSupplier);
                        command.Parameters.AddWithValue("@Alamat", (object?)supplier.Alamat ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Telepon", (object?)supplier.Telepon ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Email", (object?)supplier.Email ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ContactPerson", (object?)supplier.ContactPerson ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", supplier.IsActive);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@UpdatedBy", (object?)supplier.UpdatedBy ?? DBNull.Value);
                        
                        int affected = command.ExecuteNonQuery();
                        Logger.LogInfo($"Supplier {supplier.NamaSupplier} updated");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating supplier {supplier.IdSupplier}", ex);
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
                        UPDATE Suppliers 
                        SET IsDeleted = 1,
                            IsActive = 0,
                            DeletedAt = @DeletedAt,
                            DeletedBy = @DeletedBy
                        WHERE IdSupplier = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@DeletedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                        
                        int affected = command.ExecuteNonQuery();
                        Logger.LogInfo($"Supplier {id} soft deleted");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error soft deleting supplier {id}", ex);
                throw;
            }
        }

        public bool HardDelete(int id)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM Suppliers WHERE IdSupplier = @Id";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        int affected = command.ExecuteNonQuery();
                        Logger.LogWarning($"Supplier {id} hard deleted");
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error hard deleting supplier {id}", ex);
                throw;
            }
        }

        public List<Supplier> Search(string keyword)
        {
            var suppliers = new List<Supplier>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM Suppliers 
                        WHERE IsDeleted = 0 
                        AND (KodeSupplier LIKE @Keyword OR NamaSupplier LIKE @Keyword)
                        ORDER BY NamaSupplier";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                suppliers.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error searching suppliers with keyword {keyword}", ex);
                throw;
            }
            return suppliers;
        }

        private Supplier MapFromReader(SqlDataReader reader)
        {
            return new Supplier
            {
                IdSupplier = reader.GetInt32(reader.GetOrdinal("IdSupplier")),
                KodeSupplier = reader.GetString(reader.GetOrdinal("KodeSupplier")),
                NamaSupplier = reader.GetString(reader.GetOrdinal("NamaSupplier")),
                Alamat = reader.IsDBNull(reader.GetOrdinal("Alamat")) ? null : reader.GetString(reader.GetOrdinal("Alamat")),
                Telepon = reader.IsDBNull(reader.GetOrdinal("Telepon")) ? null : reader.GetString(reader.GetOrdinal("Telepon")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                ContactPerson = reader.IsDBNull(reader.GetOrdinal("ContactPerson")) ? null : reader.GetString(reader.GetOrdinal("ContactPerson")),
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
