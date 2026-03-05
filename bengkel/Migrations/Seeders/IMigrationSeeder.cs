using System.Data.SqlClient;

namespace bengkel.Migrations.Seeders
{
    public interface IMigrationSeeder
    {
        int Order { get; }
        string Name { get; }
        void Seed(SqlConnection conn);
    }
}
