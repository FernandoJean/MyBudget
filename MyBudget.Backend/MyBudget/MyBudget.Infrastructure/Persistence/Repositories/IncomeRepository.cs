using Dapper;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;
using System.Data;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public class IncomeRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IIncomeRepository
    {
        public async Task AddAsync(Income income, CancellationToken ctx)
        {
            const string query = @"INSERT INTO incomes (id, date, description, amount) VALUES (@Id, @Date, @Description, @Amount)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", income.Id, DbType.Guid);
            parameter.Add("@Date", income.Date, DbType.DateTime);
            parameter.Add("@Description", income.Description, DbType.String);
            parameter.Add("@Amount", income.Amount, DbType.Decimal);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Income>> GetAllAsync(DateTime? startDate, DateTime? endDate, CancellationToken ctx)
        {
            var query = "SELECT id AS Id, date AS Date, amount AS Amount, description as Description FROM incomes WHERE 1=1";

            if (startDate.HasValue)
            {
                query += " AND date >= @StartDate";
            }
            if (endDate.HasValue)
            {
                query += " AND date <= @EndDate";
            }

            query += " ORDER BY date DESC";

            var parameters = new DynamicParameters();
            parameters.Add("StartDate", startDate);
            parameters.Add("EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<Income>(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, CancellationToken ctx)
        {
            const string query = "DELETE FROM incomes WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx)
        {
            const string query = "UPDATE incomes SET description = @Description, date = @Date, amount = @Amount WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);
            parameter.Add("@Description", updateIncomeDto.Description, DbType.String);
            parameter.Add("@Date", updateIncomeDto.Date, DbType.DateTime);
            parameter.Add("@Amount", updateIncomeDto.Amount, DbType.Decimal);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Income>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, date AS Date, amount AS Amount, description AS Description FROM incomes WHERE date >= @StartDate AND date <= @EndDate ORDER BY date ASC";

            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", startDate, DbType.DateTime);
            parameters.Add("@EndDate", endDate, DbType.DateTime);

            return await ExecuteMultiReaderResultAsync<Income>(query, parameters, ctx);
        }

        public async Task<decimal> GetTotalIncomeAsync(int year, int month, CancellationToken ctx)
        {
            const string sql = @"SELECT COALESCE(SUM(amount), 0) FROM incomes WHERE YEAR(`date`) = @Year AND MONTH(`date`) = @Month";

            var parameters = new DynamicParameters();
            parameters.Add("@Year", year);
            parameters.Add("@Month", month);

            return await QuerySingleOrDefaultAsync<decimal>(sql, parameters, ctx);
        }
    }
}