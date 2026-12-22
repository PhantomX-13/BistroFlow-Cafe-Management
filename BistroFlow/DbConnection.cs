using System.Data.SqlClient;

namespace BistroFlow
{
    internal class DbConnection
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=BistroFlowDB;Integrated Security=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}