namespace MyBudget.Repositories.Mysql.Repositories
{
    using Dapper;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Interfaces.Repositories;
    using System.Data;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using System.Threading.Tasks;

    [ExcludeFromCodeCoverage]
    public class ExpenseRepository : MysqlBase, IExpenseRepository
    {
        public ExpenseRepository(MysqlConfiguration mysqlConfiguration) : base(mysqlConfiguration.ConnectionString)
        {
        }

        public async Task InsertExpense(Expense expense, CancellationToken ctx)
        {
            const string query = @"INSERT INTO expenses (id, date, amount, description, payment_status) VALUES (@Id, @Date, @Amount, @Description, @PaymentStatus)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", expense.Id, DbType.Guid);
            parameter.Add("@Date", expense.Date, DbType.DateTime);
            parameter.Add("@Amount", expense.Amount, DbType.Decimal);
            parameter.Add("@Description", expense.Description, DbType.String);
            parameter.Add("@PaymentStatus", expense.PaymentStatus, DbType.String);

            await ExecuteAsync(query, parameter, ctx);
        }
    }
}
