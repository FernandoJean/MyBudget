using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IIncomeRepository
    {
        Task AddAsync(Income income, CancellationToken ctx);

        Task<IEnumerable<Income>> GetAllAsync(DateTime? startDate, DateTime? endDate, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx);

        Task<IEnumerable<Income>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<decimal> GetTotalIncomeAsync(int year, int month, CancellationToken ctx);
    }
}