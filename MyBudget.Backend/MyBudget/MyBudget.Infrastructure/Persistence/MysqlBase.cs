using Dapper;
using MyBudget.Domain.Exceptions.Repositories;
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

                var cmd = new CommandDefinition(query, parameter, cancellationToken: ctx);
                await connection.ExecuteAsync(cmd);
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
            var cmd = new CommandDefinition(query, parameter, cancellationToken: ctx);

            return await connection.QueryAsync<T>(cmd);
        }

        protected async Task<List<T>> ExecuteMultiReaderResultAsync<T>(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            await using var connection = await _databaseConnection.GetConnection(ctx);
            var cmd = new CommandDefinition(query, parameter, cancellationToken: ctx);
            var multi = await connection.QueryMultipleAsync(cmd);
            var read = await multi.ReadAsync<T>();

            return read.ToList();
        }

        protected async Task<int> ExecuteWithRowCountAsync(string query, DynamicParameters parameter, CancellationToken ctx)
        {
            try
            {
                await using var connection = await _databaseConnection.GetConnection(ctx);
                var cmd = new CommandDefinition(query, parameter, cancellationToken: ctx);

                return await connection.ExecuteAsync(cmd);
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

        protected async Task<T?> QuerySingleOrDefaultAsync<T>(string query, DynamicParameters? parameters, CancellationToken ctx)
        {
            await using var connection = await _databaseConnection.GetConnection(ctx);
            var cmd = new CommandDefinition(query, parameters, cancellationToken: ctx);
            var result = await connection.QuerySingleOrDefaultAsync<T>(cmd);

            return result is null ? default! : result;
        }
    }
}