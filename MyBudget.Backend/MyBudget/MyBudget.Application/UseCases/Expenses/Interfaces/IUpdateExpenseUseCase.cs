using MyBudget.Domain.Dtos.Expense;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IUpdateExpenseUseCase
    {
        Task UpdateExpense(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx);
    }
}
