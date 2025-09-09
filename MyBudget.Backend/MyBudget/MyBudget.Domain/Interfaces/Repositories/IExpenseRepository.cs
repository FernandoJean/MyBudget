using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IExpenseRepository
    {
        Task InsertExpense(Expense expense, CancellationToken ctx);
        Task<IEnumerable<Expense>> GetAllExpenses(DateTime? startDate, DateTime? endDate, CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
        Task<int> Patch(Guid id, PaymentStatus paymentStatus, CancellationToken ctx);
        Task<int> Put(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx);
    }
}