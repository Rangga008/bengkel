using bengkel.Migrations.Seeders;
using System.Data.SqlClient;
using System.Text;

namespace bengkel.Helpers
{
    /// <summary>
    /// Manages database schema migrations and seeding.
    /// Tracks applied migrations in the __Migrations table.
    /// </summary>
    public static class MigrationRunner
    {
        // ── Ordered list of all migrations ──────────────────────────────────
        private static readonly List<Migrations.IMigration> AllMigrations = new()
        {
            new Migrations.M001_CreateUsers(),
            new Migrations.M002_CreateSuppliers(),
            new Migrations.M003_CreateSpareparts(),
            new Migrations.M004_CreateServices(),
            new Migrations.M005_CreatePembelian(),
            new Migrations.M006_CreatePenjualan(),
            new Migrations.M007_CreateReturn(),
            new Migrations.M008_CreateEstimasi(),
            new Migrations.M009_CreateAuditLog(),
        };

        // ── Ordered list of all seeders ──────────────────────────────────────
        private static readonly List<IMigrationSeeder> AllSeeders = new()
        {
            new S001_MasterData(),
            new S002_Users(),
        };

        // ────────────────────────────────────────────────────────────────────
        //  Public API
        // ────────────────────────────────────────────────────────────────────

        public record MigrationStatus(int Version, string Name, bool IsApplied, DateTime? AppliedAt);

        /// <summary>Creates __Migrations tracking table if it does not exist.</summary>
        public static void EnsureMigrationsTable()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            new SqlCommand(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '__Migrations')
                CREATE TABLE __Migrations (
                    Version   INT          NOT NULL PRIMARY KEY,
                    Name      NVARCHAR(200) NOT NULL,
                    AppliedAt DATETIME      NOT NULL DEFAULT GETDATE()
                );", conn).ExecuteNonQuery();
        }

        /// <summary>Returns status for every known migration.</summary>
        public static List<MigrationStatus> GetStatus()
        {
            EnsureMigrationsTable();
            var applied = GetAppliedVersions();
            return AllMigrations.Select(m => new MigrationStatus(
                m.Version, m.Name,
                applied.TryGetValue(m.Version, out var at),
                applied.TryGetValue(m.Version, out var at2) ? at2 : null
            )).ToList();
        }

        /// <summary>Returns migrations not yet applied, in order.</summary>
        public static List<Migrations.IMigration> GetPendingMigrations()
        {
            EnsureMigrationsTable();
            var applied = GetAppliedVersions();
            return AllMigrations.Where(m => !applied.ContainsKey(m.Version)).ToList();
        }

        /// <summary>
        /// Runs all pending migrations in individual transactions.
        /// Returns a log string describing each result.
        /// Throws on failure (the failing migration is rolled back; previous ones remain applied).
        /// </summary>
        public static string Migrate(Action<string>? progress = null)
        {
            EnsureMigrationsTable();
            var pending = GetPendingMigrations();
            if (pending.Count == 0)
            {
                const string msg = "✅ Tidak ada migrasi yang perlu dijalankan.";
                progress?.Invoke(msg);
                return msg;
            }

            var log = new StringBuilder();
            foreach (var m in pending)
            {
                string line;
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();
                try
                {
                    m.Up(conn, tx);
                    RecordMigration(conn, tx, m);
                    tx.Commit();
                    line = $"✅ [{m.Version:D3}] {m.Name}";
                    Logger.LogInfo($"Migration applied: {m.Version} - {m.Name}");
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    line = $"❌ [{m.Version:D3}] {m.Name} — {ex.Message}";
                    Logger.LogError($"Migration failed: {m.Version} - {m.Name}", ex);
                    log.AppendLine(line);
                    progress?.Invoke(line);
                    throw new Exception($"Migrasi gagal pada [{m.Version:D3}] {m.Name}:\n{ex.Message}", ex);
                }
                log.AppendLine(line);
                progress?.Invoke(line);
            }

            string summary = $"\n✅ {pending.Count} migrasi berhasil diterapkan.";
            log.AppendLine(summary);
            progress?.Invoke(summary);
            return log.ToString();
        }

        /// <summary>
        /// Drops all known tables in reverse FK order, recreates them, then seeds.
        /// WARNING: destroys ALL data.
        /// </summary>
        public static string Fresh(Action<string>? progress = null)
        {
            progress?.Invoke("⚠️  Memulai Fresh Migration — semua data akan dihapus...");

            // Drop in reverse FK dependency order
            DropAllTables(progress);

            // Drop tracking table so Migrate starts clean
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                new SqlCommand("DROP TABLE IF EXISTS __Migrations;", conn).ExecuteNonQuery();
            }

            progress?.Invoke("🗑️  Semua tabel berhasil dihapus.");
            progress?.Invoke("");

            var migrateLog = Migrate(progress);
            progress?.Invoke("");
            var seedLog = Seed(progress);

            return migrateLog + "\n" + seedLog;
        }

        /// <summary>Runs all seeders (skips if data already exists).</summary>
        public static string Seed(Action<string>? progress = null)
        {
            var log = new StringBuilder();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            foreach (var s in AllSeeders.OrderBy(x => x.Order))
            {
                try
                {
                    s.Seed(conn);
                    string line = $"🌱 [{s.Order:D2}] {s.Name}";
                    log.AppendLine(line);
                    progress?.Invoke(line);
                    Logger.LogInfo($"Seeder ran: {s.Name}");
                }
                catch (Exception ex)
                {
                    string line = $"❌ [{s.Order:D2}] {s.Name} — {ex.Message}";
                    log.AppendLine(line);
                    progress?.Invoke(line);
                    Logger.LogError($"Seeder failed: {s.Name}", ex);
                }
            }

            string summary = "\n✅ Seeding selesai.";
            log.AppendLine(summary);
            progress?.Invoke(summary);
            return log.ToString();
        }

        // ────────────────────────────────────────────────────────────────────
        //  Private helpers
        // ────────────────────────────────────────────────────────────────────

        private static Dictionary<int, DateTime> GetAppliedVersions()
        {
            var result = new Dictionary<int, DateTime>();
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                using var reader = new SqlCommand(
                    "SELECT Version, AppliedAt FROM __Migrations ORDER BY Version;", conn).ExecuteReader();
                while (reader.Read())
                    result[(int)reader["Version"]] = (DateTime)reader["AppliedAt"];
            }
            catch { /* table may not exist yet */ }
            return result;
        }

        private static void RecordMigration(SqlConnection conn, SqlTransaction tx, Migrations.IMigration m)
        {
            var cmd = new SqlCommand(
                "INSERT INTO __Migrations (Version, Name, AppliedAt) VALUES (@v, @n, GETDATE());",
                conn, tx);
            cmd.Parameters.AddWithValue("@v", m.Version);
            cmd.Parameters.AddWithValue("@n", m.Name);
            cmd.ExecuteNonQuery();
        }

        private static void DropAllTables(Action<string>? progress)
        {
            // Order matters: dependents first
            var dropOrder = new[]
            {
                "AuditLog",
                "DetailEstimasiService", "DetailEstimasiSparepart", "Estimasi",
                "DetailReturnPenjualan", "ReturnPenjualan",
                "DetailReturnPembelian", "ReturnPembelian",
                "DetailPenjualanService", "DetailPenjualanSparepart", "Penjualan",
                "DetailPembelian", "Pembelian",
                "Services", "Spareparts", "Suppliers", "Users",
            };

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            foreach (var table in dropOrder)
            {
                try
                {
                    new SqlCommand($"DROP TABLE IF EXISTS [{table}];", conn).ExecuteNonQuery();
                    progress?.Invoke($"  🗑 DROP {table}");
                }
                catch (Exception ex)
                {
                    progress?.Invoke($"  ⚠ DROP {table} — {ex.Message}");
                }
            }
        }
    }
}
