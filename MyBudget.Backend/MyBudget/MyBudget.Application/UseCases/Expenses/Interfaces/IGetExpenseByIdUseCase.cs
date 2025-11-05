using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IGetExpenseByIdUseCase
    {
        Task<Expense> GetExpensesById(Guid id, CancellationToken ctx);
    }
}
