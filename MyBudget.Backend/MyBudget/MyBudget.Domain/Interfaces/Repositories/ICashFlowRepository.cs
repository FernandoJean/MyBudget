using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ICashFlowRepository
    {
        Task AddAsync(CashFlow cashflow, CancellationToken ctx);
        Task<decimal> GetBalanceAsync(CancellationToken ctx);
        Task<int> DeleteAsync(Guid id, CancellationToken ctx);
        Task<CashFlow> GetCashFlowById(Guid id, CancellationToken ctx);
        Task<int> UpdateCashFlow(CashFlow cashflow, CancellationToken ctx);
        Task<IEnumerable<CashFlow>> GetCashFlowsAfter(DateTime fromDate, CancellationToken ctx);
    }
}
