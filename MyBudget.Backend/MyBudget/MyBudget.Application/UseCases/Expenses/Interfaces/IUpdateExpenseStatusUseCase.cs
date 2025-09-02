using MyBudget.Domain.Dtos.Expense;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IUpdateExpenseStatusUseCase
    {
        Task UpdateExpenseStatus(Guid id, UpdateStatusDto updateStatusDto, CancellationToken ctx);
    }
}
