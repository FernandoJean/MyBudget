namespace MyBudget.Repositories.Mysql.Repositories
{
    using Dapper;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Interfaces.Repositories;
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
    }
}
