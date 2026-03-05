using bengkel.Models.Enums;

namespace bengkel.Models
{
    /// <summary>
    /// Model untuk Audit Log (tracking aktivitas)
    /// </summary>
    public class AuditLog
    {
        public long IdAuditLog { get; set; }
        public string TableName { get; set; } = string.Empty;
        public int RecordId { get; set; }
        public AuditAction Action { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Helper properties
        public string ActionText => Action.ToString();
        public bool IsInsert => Action == AuditAction.INSERT;
        public bool IsUpdate => Action == AuditAction.UPDATE;
        public bool IsDelete => Action == AuditAction.DELETE;
        public bool IsView => Action == AuditAction.VIEW;

        /// <summary>
        /// Format audit log untuk display
        /// </summary>
        public string GetDisplayText()
        {
            return $"[{CreatedAt:yyyy-MM-dd HH:mm:ss}] {Username ?? "System"} melakukan {ActionText} pada {TableName} ID:{RecordId}";
        }

        /// <summary>
        /// Check apakah ada perubahan data
        /// </summary>
        public bool HasChanges => !string.IsNullOrEmpty(OldValue) || !string.IsNullOrEmpty(NewValue);
    }
}
