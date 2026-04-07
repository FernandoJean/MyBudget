using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ICashFlowRepository
    {
        Task AddAsync(CashFlow cashflow, CancellationToken ctx);

        Task<decimal> GetBalanceAsync(Guid userId, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<CashFlow?> GetCashFlowByIdAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<int> UpdateCashFlowAsync(CashFlow cashflow, CancellationToken ctx);

        Task<IEnumerable<CashFlow>> GetCashFlowsAfterAsync(Guid userId, DateTime fromDate, CancellationToken ctx);
    }
}