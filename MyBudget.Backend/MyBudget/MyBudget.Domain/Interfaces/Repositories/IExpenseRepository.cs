using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IExpenseRepository
    {
        Task AddAsync(Expense expense, CancellationToken ctx);

        Task<IEnumerable<Expense>> GetAllAsync(Guid userId, DateTime? startDate, DateTime? endDate, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<int> UpdateExpenseStatusAsync(Guid id, Guid userId, PaymentStatus paymentStatus, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, Guid userId, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx);

        Task<Expense?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<IEnumerable<Expense>> GetByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<decimal> GetTotalExpenseAsync(Guid userId, int year, int month, CancellationToken ctx);

        Task<IEnumerable<CategoryExpenseDto>> GetExpensesByCategoryAsync(DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<IEnumerable<SubcategoryExpenseDto>> GetExpensesBySubcategoryAsync(DateTime startDate, DateTime endDate, CancellationToken ctx);

        Task<IEnumerable<GetUpComingBillsDto>> GetUpComingBillsAsync(Guid userId, CancellationToken ctx);

        Task<IEnumerable<Guid>> GetMaterializedRecurringIdsAsync(Guid userId, int year, int month, CancellationToken ctx);

        Task<IEnumerable<Expense>> GetByInstallmentPurchaseIdAsync(Guid installmentPurchaseId, Guid userId, CancellationToken ctx);
    }
}