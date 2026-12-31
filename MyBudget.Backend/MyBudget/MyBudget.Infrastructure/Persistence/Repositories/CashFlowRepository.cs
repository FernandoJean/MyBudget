using Dapper;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class CashFlowRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), ICashFlowRepository
    {
        public async Task AddAsync(CashFlow cashflow, CancellationToken ctx)
        {
            const string query = @"INSERT INTO cash_flow (id, user_id, reference_id, flow_type, transaction_date, amount, balance_after) VALUES (@Id, @UserId, @ReferenceId, @FlowType, @TransactionDate, @Amount, @BalanceAfter)";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", cashflow.Id);
            parameters.Add("@UserId", cashflow.UserId);
            parameters.Add("@ReferenceId", cashflow.ReferenceId);
            parameters.Add("@FlowType", cashflow.FlowType);
            parameters.Add("@TransactionDate", cashflow.TransactionDate);
            parameters.Add("@Amount", cashflow.Amount);
            parameters.Add("@BalanceAfter", cashflow.BalanceAfter);

            await ExecuteAsync(query, parameters, ctx);
        }

        public async Task<decimal> GetBalanceAsync(Guid userId, CancellationToken ctx)
        {
            const string query = "SELECT COALESCE(SUM(CASE WHEN flow_type = @IncomeType THEN amount ELSE -amount END), 0) FROM cash_flow WHERE user_id = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@IncomeType", FlowType.Income);

            var result = await QuerySingleOrDefaultAsync<decimal?>(query, parameters, ctx);

            return result ?? 0;
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = @"DELETE FROM cash_flow WHERE reference_id = @Id AND user_id = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameters, ctx);
        }

        public async Task<CashFlow?> GetCashFlowByIdAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, reference_id AS ReferenceId, flow_type AS FlowType, transaction_date AS TransactionDate, amount AS Amount, balance_after AS BalanceAfter FROM cash_flow WHERE reference_id = @Id AND user_id = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);

            return await QuerySingleOrDefaultAsync<CashFlow>(query, parameters, ctx);
        }

        public async Task<int> UpdateCashFlowAsync(CashFlow cashflow, CancellationToken ctx)
        {
            const string query = @"UPDATE cash_flow SET transaction_date = @TransactionDate, amount = @Amount, balance_after = @BalanceAfter WHERE id = @Id";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", cashflow.Id);
            parameters.Add("@TransactionDate", cashflow.TransactionDate);
            parameters.Add("@Amount", cashflow.Amount);
            parameters.Add("@BalanceAfter", cashflow.BalanceAfter);

            return await ExecuteWithRowCountAsync(query, parameters, ctx);
        }

        public async Task<IEnumerable<CashFlow>> GetCashFlowsAfterAsync(Guid userId, DateTime fromDate, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, reference_id AS ReferenceId, flow_type AS FlowType, transaction_date AS TransactionDate, amount AS Amount, balance_after AS BalanceAfter FROM cash_flow WHERE transaction_date > @TransactionDate AND user_id = @UserId ORDER BY transaction_date ASC, created_at ASC, id ASC";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@TransactionDate", fromDate);

            return await QueryAsync<CashFlow>(query, parameters, ctx);
        }
    }
}