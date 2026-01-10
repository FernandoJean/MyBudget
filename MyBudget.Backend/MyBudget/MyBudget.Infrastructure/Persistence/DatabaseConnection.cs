using MySql.Data.MySqlClient;

namespace MyBudget.Infrastructure.Persistence
{
    public sealed class DatabaseConnection(string connectionString)
    {
        private readonly string _connectionString = string.IsNullOrWhiteSpace(connectionString) ? throw new ArgumentNullException(nameof(connectionString)) : connectionString;

        public async Task<MySqlConnection> GetConnection(CancellationToken ctx)
        {
            var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync(ctx);

            return connection;
        }
    }
}