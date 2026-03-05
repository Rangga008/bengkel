using bengkel.Helpers;
using bengkel.Models;
using bengkel.Models.Enums;
using System.Data.SqlClient;

namespace bengkel.DataAccess
{
    public class AuditLogRepository
    {
        public bool Insert(AuditLog log)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO AuditLog (TableName, RecordId, Action, OldValue, NewValue, UserId, Username, IpAddress, UserAgent, CreatedAt)
                        VALUES (@TableName, @RecordId, @Action, @OldValue, @NewValue, @UserId, @Username, @IpAddress, @UserAgent, @CreatedAt)";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TableName", log.TableName);
                        command.Parameters.AddWithValue("@RecordId", log.RecordId);
                        command.Parameters.AddWithValue("@Action", log.Action.ToString());
                        command.Parameters.AddWithValue("@OldValue", (object?)log.OldValue ?? DBNull.Value);
                        command.Parameters.AddWithValue("@NewValue", (object?)log.NewValue ?? DBNull.Value);
                        command.Parameters.AddWithValue("@UserId", (object?)log.UserId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Username", (object?)log.Username ?? DBNull.Value);
                        command.Parameters.AddWithValue("@IpAddress", (object?)log.IpAddress ?? DBNull.Value);
                        command.Parameters.AddWithValue("@UserAgent", (object?)log.UserAgent ?? DBNull.Value);
                        command.Parameters.AddWithValue("@CreatedAt", log.CreatedAt);
                        
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error inserting audit log", ex);
                return false; // Don't throw, audit should not break main flow
            }
        }

        public List<AuditLog> GetAll(int pageSize = 100, int pageNumber = 1)
        {
            var logs = new List<AuditLog>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM AuditLog
                        ORDER BY CreatedAt DESC
                        OFFSET @Offset ROWS
                        FETCH NEXT @PageSize ROWS ONLY";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                        command.Parameters.AddWithValue("@PageSize", pageSize);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                logs.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting audit logs", ex);
                throw;
            }
            return logs;
        }

        public List<AuditLog> GetByTable(string tableName, int recordId)
        {
            var logs = new List<AuditLog>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM AuditLog
                        WHERE TableName = @TableName AND RecordId = @RecordId
                        ORDER BY CreatedAt DESC";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TableName", tableName);
                        command.Parameters.AddWithValue("@RecordId", recordId);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                logs.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting audit logs for {tableName} {recordId}", ex);
                throw;
            }
            return logs;
        }

        public List<AuditLog> GetByUser(int userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var logs = new List<AuditLog>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM AuditLog
                        WHERE UserId = @UserId";
                    
                    if (startDate.HasValue)
                        query += " AND CreatedAt >= @StartDate";
                    if (endDate.HasValue)
                        query += " AND CreatedAt <= @EndDate";
                    
                    query += " ORDER BY CreatedAt DESC";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        if (startDate.HasValue)
                            command.Parameters.AddWithValue("@StartDate", startDate.Value);
                        if (endDate.HasValue)
                            command.Parameters.AddWithValue("@EndDate", endDate.Value);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                logs.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting audit logs for user {userId}", ex);
                throw;
            }
            return logs;
        }

        public List<AuditLog> GetByAction(AuditAction action, DateTime? startDate = null, DateTime? endDate = null)
        {
            var logs = new List<AuditLog>();
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM AuditLog
                        WHERE Action = @Action";
                    
                    if (startDate.HasValue)
                        query += " AND CreatedAt >= @StartDate";
                    if (endDate.HasValue)
                        query += " AND CreatedAt <= @EndDate";
                    
                    query += " ORDER BY CreatedAt DESC";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Action", action.ToString());
                        if (startDate.HasValue)
                            command.Parameters.AddWithValue("@StartDate", startDate.Value);
                        if (endDate.HasValue)
                            command.Parameters.AddWithValue("@EndDate", endDate.Value);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                logs.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error getting audit logs for action {action}", ex);
                throw;
            }
            return logs;
        }

        public int GetTotalCount()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM AuditLog";
                    
                    using (var command = new SqlCommand(query, connection))
                    {
                        return (int)command.ExecuteScalar()!;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error getting audit log count", ex);
                throw;
            }
        }

        private AuditLog MapFromReader(SqlDataReader reader)
        {
            return new AuditLog
            {
                IdAuditLog = reader.GetInt64(reader.GetOrdinal("IdAuditLog")),
                TableName = reader.GetString(reader.GetOrdinal("TableName")),
                RecordId = reader.GetInt32(reader.GetOrdinal("RecordId")),
                Action = Enum.Parse<AuditAction>(reader.GetString(reader.GetOrdinal("Action"))),
                OldValue = reader.IsDBNull(reader.GetOrdinal("OldValue")) ? null : reader.GetString(reader.GetOrdinal("OldValue")),
                NewValue = reader.IsDBNull(reader.GetOrdinal("NewValue")) ? null : reader.GetString(reader.GetOrdinal("NewValue")),
                UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? null : reader.GetInt32(reader.GetOrdinal("UserId")),
                Username = reader.IsDBNull(reader.GetOrdinal("Username")) ? null : reader.GetString(reader.GetOrdinal("Username")),
                IpAddress = reader.IsDBNull(reader.GetOrdinal("IpAddress")) ? null : reader.GetString(reader.GetOrdinal("IpAddress")),
                UserAgent = reader.IsDBNull(reader.GetOrdinal("UserAgent")) ? null : reader.GetString(reader.GetOrdinal("UserAgent")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            };
        }
    }
}
