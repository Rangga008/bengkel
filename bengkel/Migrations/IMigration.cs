using System.Data.SqlClient;

namespace bengkel.Migrations
{
    public interface IMigration
    {
        int Version { get; }
        string Name { get; }
        void Up(SqlConnection conn, SqlTransaction tx);
        void Down(SqlConnection conn, SqlTransaction tx);
    }
}
