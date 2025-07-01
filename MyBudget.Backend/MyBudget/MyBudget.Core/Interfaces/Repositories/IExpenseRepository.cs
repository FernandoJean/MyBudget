namespace MyBudget.Core.Interfaces.Repositories
{
    using MyBudget.Core.Dtos.Expense;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Enums;

    public interface IExpenseRepository
    {
        Task InsertExpense(Expense expense, CancellationToken ctx);
        Task<IEnumerable<Expense>> GetAllExpenses(DateTime? startDate, DateTime? endDate, CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
        Task<int> Patch(Guid id, PaymentStatus paymentStatus, CancellationToken ctx);
        Task<int> Put(Guid id, UpdateExpenseDto updateExpenseDto, CancellationToken ctx);
    }
}