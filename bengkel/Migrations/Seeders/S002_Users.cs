using bengkel.DataAccess;
using bengkel.Helpers;
using bengkel.Models;
using System.Data.SqlClient;

namespace bengkel.Migrations.Seeders
{
    /// <summary>Seeds default users (admin/kasir/owner) with password admin123.</summary>
    public class S002_Users : IMigrationSeeder
    {
        public int Order => 2;
        public string Name => "Default Users (admin / kasir / owner)";

        public void Seed(SqlConnection conn)
        {
            int userCount = (int)new SqlCommand(
                "SELECT COUNT(*) FROM Users;", conn).ExecuteScalar()!;
            if (userCount > 0) return;   // already seeded

            string hash = PasswordHelper.HashPassword("admin123");
            var users = new[]
            {
                ("admin",  "Administrator", "Admin"),
                ("kasir",  "Kasir 1",       "Kasir"),
                ("owner",  "Pemilik",        "Owner"),
            };

            foreach (var (username, nama, role) in users)
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO Users (Username, PasswordHash, Role, NamaLengkap, IsActive, IsDeleted, CreatedAt)
                    VALUES (@u, @p, @r, @n, 1, 0, GETDATE());", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", hash);
                cmd.Parameters.AddWithValue("@r", role);
                cmd.Parameters.AddWithValue("@n", nama);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
