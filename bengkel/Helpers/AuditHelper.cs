using bengkel.DataAccess;
using bengkel.Models;
using bengkel.Models.Enums;

namespace bengkel.Helpers
{
    /// <summary>
    /// Helper untuk mencatat audit log secara mudah
    /// </summary>
    public static class AuditHelper
    {
        private static readonly AuditLogRepository _repo = new AuditLogRepository();

        public static void Log(string tableName, int recordId, AuditAction action,
            string? oldValue = null, string? newValue = null)
        {
            try
            {
                var log = new AuditLog
                {
                    TableName = tableName,
                    RecordId = recordId,
                    Action = action,
                    OldValue = oldValue,
                    NewValue = newValue,
                    UserId = SessionManager.CurrentUser?.IdUser,
                    Username = SessionManager.CurrentUser?.Username,
                    CreatedAt = DateTime.Now
                };
                _repo.Insert(log);
            }
            catch
            {
                // Audit log tidak boleh mengganggu alur utama
            }
        }
    }
}
