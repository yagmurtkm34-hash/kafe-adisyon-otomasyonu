using System.Data.SqlClient;

namespace KafeAdisyonSistemi
{
    public static class Baglanti
    {
        public static string ConnectionString =
            @"Server=localhost;Database=KafeAdisyonDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}

