using Dapper;
using MyBudget.Infrastructure.Persistence.Exceptions;
using MySql.Data.MySqlClient;

namespace MyBudget.Infrastructure.Persistence
{
    public class MysqlBase(DatabaseConnection databaseConnection)
    {
        private readonly DatabaseConnection _databaseConnection = databaseConnection;

        protected async Task ExecuteAsync(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            try
            {
                await using var connection = await _databaseConnection.GetConnection(ctx);

                await connection.ExecuteAsync(query, parameter);
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.DuplicateEntry)
            {
                throw new DuplicateEntryException();
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.ForeignKeyConstraint)
            {
                throw new ForeignKeyConstraintException();
            }
        }

        protected async Task<IEnumerable<T>> QueryAsync<T>(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            await using var connection = await _databaseConnection.GetConnection(ctx);

            return await connection.QueryAsync<T>(query, parameter);
        }

        protected async Task<List<T>> ExecuteMultiReaderResultAsync<T>(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            await using var connection = await _databaseConnection.GetConnection(ctx);

            var multi = await connection.QueryMultipleAsync(query, parameter);

            return multi.ReadAsync<T>().Result.ToList();
        }

        protected async Task<int> ExecuteAsyncWithRowCount(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            try
            {
                await using var connection = await _databaseConnection.GetConnection(ctx);

                return await connection.ExecuteAsync(query, parameter);
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.DuplicateEntry)
            {
                throw new DuplicateEntryException();
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.ForeignKeyConstraint)
            {
                throw new ForeignKeyConstraintException();
            }
            catch (MySqlException ex) when (ex.Number == MysqlErrorCodes.EntityWithRelationsException)
            {
                throw new CannotDeleteEntityWithRelationsException();
            }
        }

        protected async Task<T> QuerySingleOrDefaultAsync<T>(string query, DynamicParameters? parameters, CancellationToken ctx)
        {
            await using var connection = await _databaseConnection.GetConnection(ctx);

            return await connection.QuerySingleOrDefaultAsync<T>(query, parameters) ?? default!;
        }
    }
}