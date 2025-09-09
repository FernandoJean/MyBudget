using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IIncomeRepository
    {
        Task InsertIncome(Income income, CancellationToken ctx);
        Task<IEnumerable<Income>> GetAllIncomes(DateTime? startDate, DateTime? endDate, CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
        Task<int> Put(Guid id, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx);
    }
}
