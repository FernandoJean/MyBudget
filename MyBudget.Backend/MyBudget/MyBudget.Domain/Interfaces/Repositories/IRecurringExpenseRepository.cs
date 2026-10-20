namespace MyBudget.Domain.Interfaces.Repositories;

using MyBudget.Domain.Entities;

public interface IRecurringExpenseRepository
{
    Task AddAsync(RecurringExpense recurringExpense, CancellationToken ctx);

    Task<IEnumerable<RecurringExpense>> GetAllActiveByUserIdAsync(Guid userId, CancellationToken ctx);

    Task<decimal> GetMovingAverageAmountAsync(Guid recurringExpenseId, int monthsCount, CancellationToken ctx);

    Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);

    Task<int> UpdateAsync(RecurringExpense recurringExpense, CancellationToken ctx);

    Task<RecurringExpense?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx);
}