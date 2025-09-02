namespace MyBudget.Repositories.Mysql.Repositories
{
    using Dapper;
    using MyBudget.Domain.Dtos.Income;
    using MyBudget.Domain.Entities;
    using MyBudget.Domain.Interfaces.Repositories;
    using System.Data;
    using System.Diagnostics.CodeAnalysis;

    [ExcludeFromCodeCoverage]
    public class IncomeRepository : MysqlBase, IIncomeRepository
    {
        public IncomeRepository(MysqlConfiguration mysqlConfiguration) : base(mysqlConfiguration.ConnectionString)
        {
        }

        public async Task InsertIncome(Income income, CancellationToken ctx)
        {
            const string query = @"INSERT INTO incomes (id, date, description, amount) VALUES (@Id, @Date, @Description, @Amount)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", income.Id, DbType.Guid);
            parameter.Add("@Date", income.Date, DbType.Date);
            parameter.Add("@Description", income.Description, DbType.String);
            parameter.Add("@Amount", income.Amount, DbType.Double);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Income>> GetAllIncomes(DateTime? startDate, DateTime? endDate, CancellationToken ctx)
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

        public async Task<int> Delete(Guid id, CancellationToken ctx)
        {
            const string query = "DELETE FROM incomes WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await ExecuteAsyncWithRowCount(query, parameter, ctx);
        }


        public async Task<int> Put(Guid id, UpdateIncomeDto updateIncomeDto, CancellationToken ctx)
        {
            const string query = "UPDATE incomes SET description = @Description, date = @Date, amount = @Amount WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);
            parameter.Add("@Description", updateIncomeDto.Description, DbType.String);
            parameter.Add("@Date", updateIncomeDto.Date, DbType.DateTime);
            parameter.Add("@Amount", updateIncomeDto.Amount, DbType.Decimal);

            return await ExecuteAsyncWithRowCount(query, parameter, ctx);
        }
    }
}
