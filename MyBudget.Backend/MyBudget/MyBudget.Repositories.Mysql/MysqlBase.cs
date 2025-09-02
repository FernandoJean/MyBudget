namespace MyBudget.Repositories.Mysql
{
    using Dapper;
    using MyBudget.Domain.Exceptions.Repositories;
    using MySql.Data.MySqlClient;

    public class MysqlBase
    {
        private readonly string ConnectionString;

        protected MysqlBase(string connectionString)
        {
            ConnectionString = connectionString;
        }

        protected MySqlConnection CreateMySqlConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        protected async Task ExecuteAsync(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            using MySqlConnection mySqlConnection = CreateMySqlConnection();

            try
            {
                await mySqlConnection.OpenAsync(ctx);

                await mySqlConnection.ExecuteAsync(query, parameter);
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.DuplicateEntry)
            {
                throw new DuplicateEntryException();
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.ForeignKeyConstraint)
            {
                throw new ForeignKeyConstraintException();
            }
            finally
            {
                await mySqlConnection.CloseAsync();
            }
        }

        protected async Task<IEnumerable<T>> QueryAsync<T>(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            using MySqlConnection mySqlConnection = CreateMySqlConnection();

            try
            {
                await mySqlConnection.OpenAsync(ctx);

                return await mySqlConnection.QueryAsync<T>(query, parameter);
            }
            finally
            {
                await mySqlConnection.CloseAsync();
            }
        }

        protected async Task<List<T>> ExecuteMultiReaderResultAsync<T>(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            using MySqlConnection mySqlConnection = CreateMySqlConnection();
            try
            {
                await mySqlConnection.OpenAsync(ctx);

                var multi = await mySqlConnection.QueryMultipleAsync(query, parameter);

                return multi.ReadAsync<T>().Result.ToList();
            }
            finally
            {
                await mySqlConnection.CloseAsync();
            }
        }

        protected async Task<int> ExecuteAsyncWithRowCount(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            using MySqlConnection mySqlConnection = CreateMySqlConnection();

            try
            {
                await mySqlConnection.OpenAsync(ctx);

                return await mySqlConnection.ExecuteAsync(query, parameter);
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.DuplicateEntry)
            {
                throw new DuplicateEntryException();
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.ForeignKeyConstraint)
            {
                throw new ForeignKeyConstraintException();
            }
            catch(MySqlException ex) when (ex.Number == MysqlErrorCodes.EntityWithRelationsException)
            {
                throw new CannotDeleteEntityWithRelationsException();
            }
            finally
            {
                await mySqlConnection.CloseAsync();
            }
        }
    }
}
