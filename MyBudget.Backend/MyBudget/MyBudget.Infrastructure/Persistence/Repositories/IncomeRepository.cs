using Dapper;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public class IncomeRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IIncomeRepository
    {
        public async Task AddAsync(Income income, CancellationToken ctx)
        {
            const string query = @"INSERT INTO incomes (id, user_id, transaction_date, description, amount) VALUES (@Id, @UserId, @TransactionDate, @Description, @Amount)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", income.Id);
            parameter.Add("@UserId", income.UserId);
            parameter.Add("@TransactionDate", income.TransactionDate);
            parameter.Add("@Description", income.Description);
            parameter.Add("@Amount", income.Amount);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Income>> GetAllAsync(Guid userId, DateTime? startDate, DateTime? endDate, CancellationToken ctx)
        {
            var query = "SELECT id AS Id, transaction_date AS TransactionDate, amount AS Amount, description as Description FROM incomes WHERE user_id = @UserId";

            if (startDate.HasValue)
            {
                query += " AND transaction_date >= @StartDate";
            }
            if (endDate.HasValue)
            {
                query += " AND transaction_date <= @EndDate";
            }

            query += " ORDER BY transaction_date DESC";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@StartDate", startDate);
            parameters.Add("@EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<Income>(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = "DELETE FROM incomes WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, Guid userId, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx)
        {
            const string query = "UPDATE incomes SET description = @Description, transaction_date = @TransactionDate, amount = @Amount WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);
            parameter.Add("@Description", updateIncomeDto.Description);
            parameter.Add("@TransactionDate", updateIncomeDto.TransactionDate);
            parameter.Add("@Amount", updateIncomeDto.Amount);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Income>> GetByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, transaction_date AS TransactionDate, amount AS Amount, description AS Description FROM incomes WHERE user_id = @UserId AND transaction_date >= @StartDate AND transaction_date <= @EndDate ORDER BY transaction_date ASC";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@StartDate", startDate);
            parameters.Add("@EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<Income>(query, parameters, ctx);
        }

        public async Task<decimal> GetTotalIncomeAsync(Guid userId, int year, int month, CancellationToken ctx)
        {
            const string sql = @"SELECT COALESCE(SUM(amount), 0) FROM incomes WHERE user_id = @UserId AND YEAR(`transaction_date`) = @Year AND MONTH(`transaction_date`) = @Month";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@Year", year);
            parameters.Add("@Month", month);

            return await QuerySingleOrDefaultAsync<decimal>(sql, parameters, ctx);
        }
    }
}