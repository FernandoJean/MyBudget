using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IExpenseRepository
    {
        Task AddAsync(Expense expense, CancellationToken ctx);

        Task<IEnumerable<Expense>> GetAllAsync(DateTime? startDate, DateTime? endDate, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, CancellationToken ctx);

        Task<int> UpdateExpenseStatusAsync(Guid id, PaymentStatus paymentStatus, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx);

        Task<Expense?> GetByIdAsync(Guid id, CancellationToken ctx);

        Task<IEnumerable<Expense>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<decimal> GetTotalExpenseAsync(int year, int month, CancellationToken ctx);

        Task<IEnumerable<CategoryExpenseDto>> GetExpensesByCategoryAsync(DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<IEnumerable<SubcategoryExpenseDto>> GetExpensesBySubcategoryAsync(DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<IEnumerable<GetUpComingBillsDto>> GetUpComingBillsAsync(CancellationToken ctx);
    }
}