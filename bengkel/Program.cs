using bengkel.Forms;
using bengkel.Helpers;

namespace bengkel
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Logger.LogInfo("Aplikasi dimulai");

            // Test database connection
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show(
                    "Tidak dapat terhubung ke database. Pastikan SQL Server berjalan dan connection string sudah benar.",
                    "Error Koneksi Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Logger.LogError("Gagal koneksi ke database saat startup");
                return;
            }

            // Check untuk seed users jika ada parameter --seed-users
            if (args.Length > 0 && args[0] == "--seed-users")
            {
                Console.WriteLine("Running user seeder...");
                UserSeeder.SeedDefaultUsers();
                Console.WriteLine("\nPress any key to continue to login...");
                Console.ReadKey();
            }

            // Check untuk debug jika ada parameter --debug
            if (args.Length > 0 && args[0] == "--debug")
            {
                Application.Run(new DebugForm());
                return;
            }

            // Jalankan migration jika ada yang belum diterapkan
            try
            {
                MigrationRunner.EnsureMigrationsTable();
                var pending = MigrationRunner.GetPendingMigrations();
                if (pending.Count > 0)
                {
                    Application.Run(new MigrationForm());
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Gagal memeriksa migrasi: {ex.Message}");
                // Lanjut ke login walau gagal cek migrasi
            }

            Application.Run(new LoginForm());

            Logger.LogInfo("Aplikasi ditutup");
        }
    }
}
