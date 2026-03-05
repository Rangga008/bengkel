using System.Data.SqlClient;
using bengkel.Helpers;
using bengkel.Models;

namespace bengkel.DataAccess
{
    public class UserRepository
    {
        public User? GetByUsername(string username)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT IdUser, Username, PasswordHash, Role, NamaLengkap, Email, Telepon, IsActive, IsDeleted, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy
                        FROM Users 
                        WHERE Username = @Username AND IsActive = 1 AND IsDeleted = 0";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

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
                Logger.LogError($"Error getting user by username: {username}", ex);
                throw;
            }

            return null;
        }

        public List<User> GetAll(bool includeDeleted = false)
        {
            var users = new List<User>();

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = includeDeleted
                        ? "SELECT IdUser, Username, PasswordHash, Role, NamaLengkap, Email, Telepon, IsActive, IsDeleted, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy FROM Users ORDER BY NamaLengkap"
                        : "SELECT IdUser, Username, PasswordHash, Role, NamaLengkap, Email, Telepon, IsActive, IsDeleted, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy FROM Users WHERE IsDeleted = 0 ORDER BY NamaLengkap";

                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(MapFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting all users", ex);
                throw;
            }

            return users;
        }

        public bool Insert(User user)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO Users (Username, PasswordHash, Role, NamaLengkap, Email, Telepon, IsActive, IsDeleted, CreatedAt, CreatedBy) 
                        VALUES (@Username, @PasswordHash, @Role, @NamaLengkap, @Email, @Telepon, @IsActive, @IsDeleted, @CreatedAt, @CreatedBy);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", user.Username);
                        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                        command.Parameters.AddWithValue("@Role", user.Role);
                        command.Parameters.AddWithValue("@NamaLengkap", user.NamaLengkap);
                        command.Parameters.AddWithValue("@Email", (object?)user.Email ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Telepon", (object?)user.Telepon ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", user.IsActive);
                        command.Parameters.AddWithValue("@IsDeleted", user.IsDeleted);
                        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@CreatedBy", (object?)user.CreatedBy ?? DBNull.Value);

                        user.IdUser = (int)command.ExecuteScalar()!;
                        Logger.LogInfo($"User baru ditambahkan: {user.Username}");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error inserting user: {user.Username}", ex);
                throw;
            }
        }

        public bool Update(User user)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Users 
                        SET Username = @Username,
                            PasswordHash = @PasswordHash,
                            Role = @Role,
                            NamaLengkap = @NamaLengkap,
                            Email = @Email,
                            Telepon = @Telepon,
                            IsActive = @IsActive,
                            UpdatedAt = @UpdatedAt,
                            UpdatedBy = @UpdatedBy
                        WHERE IdUser = @Id AND IsDeleted = 0";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", user.IdUser);
                        command.Parameters.AddWithValue("@Username", user.Username);
                        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                        command.Parameters.AddWithValue("@Role", user.Role);
                        command.Parameters.AddWithValue("@NamaLengkap", user.NamaLengkap);
                        command.Parameters.AddWithValue("@Email", (object?)user.Email ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Telepon", (object?)user.Telepon ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IsActive", user.IsActive);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@UpdatedBy", (object?)user.UpdatedBy ?? DBNull.Value);

                        int result = command.ExecuteNonQuery();
                        Logger.LogInfo($"User diupdate: {user.Username}");
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating user: {user.Username}", ex);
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
                        UPDATE Users 
                        SET IsDeleted = 1,
                            IsActive = 0,
                            DeletedAt = @DeletedAt,
                            DeletedBy = @DeletedBy
                        WHERE IdUser = @Id";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@DeletedAt", DateTime.Now);
                        command.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);

                        int result = command.ExecuteNonQuery();
                        Logger.LogInfo($"User {id} soft deleted");
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error soft deleting user {id}", ex);
                throw;
            }
        }

        public bool UpdatePassword(int id, string newPasswordHash)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Users SET PasswordHash = @PasswordHash, UpdatedAt = @UpdatedAt WHERE IdUser = @Id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
                        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                        Logger.LogInfo($"Password updated for user {id}");
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error updating password for user {id}", ex);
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
                    string query = "DELETE FROM Users WHERE IdUser = @Id";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        int result = command.ExecuteNonQuery();
                        Logger.LogWarning($"User {id} hard deleted");
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error hard deleting user {id}", ex);
                throw;
            }
        }

        public bool RestoreUser(int id)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                string query = @"UPDATE Users 
                                 SET IsDeleted = 0, IsActive = 1, 
                                     DeletedAt = NULL, DeletedBy = NULL,
                                     UpdatedAt = @UpdatedAt
                                 WHERE IdUser = @Id";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
                int rows = cmd.ExecuteNonQuery();
                Logger.LogInfo($"User {id} restored/re-activated");
                return rows > 0;
            }
            catch (Exception ex) { Logger.LogError($"Error restoring user {id}", ex); return false; }
        }

        private User MapFromReader(SqlDataReader reader)
        {
            return new User
            {
                IdUser = reader.GetInt32(reader.GetOrdinal("IdUser")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                NamaLengkap = reader.GetString(reader.GetOrdinal("NamaLengkap")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                Telepon = reader.IsDBNull(reader.GetOrdinal("Telepon")) ? null : reader.GetString(reader.GetOrdinal("Telepon")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedBy")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetInt32(reader.GetOrdinal("UpdatedBy"))
            };
        }
    }
}
