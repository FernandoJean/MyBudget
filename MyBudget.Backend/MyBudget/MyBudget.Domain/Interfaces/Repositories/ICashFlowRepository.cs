using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ICashFlowRepository
    {
        Task AddAsync(CashFlow cashflow, CancellationToken ctx);

        Task<decimal> GetBalanceAsync(CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, CancellationToken ctx);

        Task<CashFlow?> GetCashFlowByIdAsync(Guid id, CancellationToken ctx);

        Task<int> UpdateCashFlowAsync(CashFlow cashflow, CancellationToken ctx);

        Task<IEnumerable<CashFlow>> GetCashFlowsAfterAsync(DateTime fromDate, CancellationToken ctx);
    }
}