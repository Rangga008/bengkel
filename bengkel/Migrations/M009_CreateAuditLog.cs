using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public class M009_CreateAuditLog : IMigration
    {
        public int Version => 9;
        public string Name => "Create AuditLog Table";

        public void Up(SqlConnection conn, SqlTransaction tx)
        {
            var sql = @"
                CREATE TABLE AuditLog (
                    IdAuditLog BIGINT IDENTITY(1,1) PRIMARY KEY,
                    TableName NVARCHAR(50) NOT NULL,
                    RecordId INT NOT NULL,
                    Action NVARCHAR(20) NOT NULL CHECK (Action IN ('INSERT','UPDATE','DELETE','VIEW')),
                    OldValue NVARCHAR(MAX) NULL,
                    NewValue NVARCHAR(MAX) NULL,
                    UserId INT NULL FOREIGN KEY REFERENCES Users(IdUser),
                    Username NVARCHAR(50) NULL,
                    IpAddress NVARCHAR(50) NULL,
                    UserAgent NVARCHAR(255) NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                );
                CREATE INDEX IX_AuditLog_TableName ON AuditLog(TableName);
                CREATE INDEX IX_AuditLog_RecordId ON AuditLog(RecordId);
                CREATE INDEX IX_AuditLog_Action ON AuditLog(Action);
                CREATE INDEX IX_AuditLog_UserId ON AuditLog(UserId);
                CREATE INDEX IX_AuditLog_CreatedAt ON AuditLog(CreatedAt);";
            new SqlCommand(sql, conn, tx).ExecuteNonQuery();
        }

        public void Down(SqlConnection conn, SqlTransaction tx)
        {
            new SqlCommand("DROP TABLE IF EXISTS AuditLog;", conn, tx).ExecuteNonQuery();
        }
    }
}
