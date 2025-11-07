using Dapper;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;
using System.Data;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class CashFlowRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), ICashFlowRepository
    {
        public async Task AddAsync(CashFlow cashflow, CancellationToken ctx)
        {
            const string query = @"INSERT INTO cash_flow (id, reference_id, flow_type, date, amount, balance_after) VALUES (@Id, @ReferenceId, @FlowType, @Date, @Amount, @BalanceAfter)";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", cashflow.Id, DbType.Guid);
            parameters.Add("@ReferenceId", cashflow.ReferenceId, DbType.Guid);
            parameters.Add("@FlowType", cashflow.FlowType, DbType.Int64);
            parameters.Add("@Date", cashflow.Date, DbType.DateTime);
            parameters.Add("@Amount", cashflow.Amount, DbType.Decimal);
            parameters.Add("@BalanceAfter", cashflow.BalanceAfter, DbType.Decimal);

            await ExecuteAsync(query, parameters, ctx);
        }

        public async Task<decimal> GetBalanceAsync(CancellationToken ctx)
        {
            const string query = "SELECT balance_after FROM cash_flow ORDER BY date DESC, created_at DESC, id DESC LIMIT 1";

            var result = await QuerySingleOrDefaultAsync<decimal?>(query, null, ctx);
            
            return result ?? 0;
        }

        public async Task<int> DeleteAsync(Guid id, CancellationToken ctx)
        {
            const string query = @"DELETE FROM cash_flow WHERE reference_id = @Id";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id, DbType.Guid);

            return await ExecuteAsyncWithRowCount(query, parameters, ctx);
        }

        public async Task<CashFlow> GetCashFlowById(Guid id, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, reference_id AS ReferenceId, flow_type AS FlowType, date AS Date, amount AS Amount, balance_after AS BalanceAfter FROM cash_flow WHERE reference_id = @Id";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id, DbType.Guid);

            return await QuerySingleOrDefaultAsync<CashFlow>(query, parameters, ctx);
        }

        public async Task<int> UpdateCashFlow(CashFlow cashflow, CancellationToken ctx)
        {
            const string query = @"UPDATE cash_flow SET date = @Date, amount = @Amount, balance_after = @BalanceAfter WHERE id = @Id";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", cashflow.Id, DbType.Guid);
            parameters.Add("@Date", cashflow.Date, DbType.DateTime);
            parameters.Add("@Amount", cashflow.Amount, DbType.Decimal);
            parameters.Add("@BalanceAfter", cashflow.BalanceAfter, DbType.Decimal);
            

            return await ExecuteAsyncWithRowCount(query, parameters, ctx);
        }

        public async Task<IEnumerable<CashFlow>> GetCashFlowsAfter(DateTime fromDate, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, reference_id AS ReferenceId, flow_type AS FlowType, date AS Date, amount AS Amount, balance_after AS BalanceAfter FROM cash_flow WHERE date > @Date ORDER BY date ASC, created_at ASC, id ASC";

            var parameters = new DynamicParameters();
            parameters.Add("@Date", fromDate, DbType.DateTime);

            return await QueryAsync<CashFlow>(query, parameters, ctx);
        }
    }
}