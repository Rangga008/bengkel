using System.Configuration;
using System.Data.SqlClient;

namespace bengkel.Helpers
{
    public static class DatabaseHelper
    {
        private static string? _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    _connectionString = ConfigurationManager.ConnectionStrings["BengkelDB"]?.ConnectionString;
                    
                    if (string.IsNullOrEmpty(_connectionString))
                    {
                        throw new InvalidOperationException("Connection string 'BengkelDB' tidak ditemukan di App.config");
                    }
                }
                return _connectionString;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Test koneksi database gagal", ex);
                return false;
            }
        }
    }
}
