using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IIncomeRepository
    {
        Task AddAsync(Income income, CancellationToken ctx);

        Task<IEnumerable<Income>> GetAllAsync(Guid userId, DateTime? startDate, DateTime? endDate, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, Guid userId, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx);

        Task<IEnumerable<Income>> GetByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<decimal> GetTotalIncomeAsync(Guid userId, int year, int month, CancellationToken ctx);
    }
}