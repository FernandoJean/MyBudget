using MySql.Data.MySqlClient;

namespace MyBudget.Infrastructure.Persistence
{
    public sealed class DatabaseConnection(string connectionString)
    {
        private readonly string _connectionString = connectionString;

        public MySqlConnection GetConnection()
        {
            var connection = new MySqlConnection(_connectionString);
            connection.Open();

            return connection;
        }
    }
}
