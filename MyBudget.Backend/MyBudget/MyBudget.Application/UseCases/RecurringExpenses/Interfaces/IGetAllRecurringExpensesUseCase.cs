using MyBudget.Domain.Dtos.RecurringExpense;

namespace MyBudget.Application.UseCases.RecurringExpenses.Interfaces
{
    public interface IGetAllRecurringExpensesUseCase
    {
        Task<IEnumerable<RecurringExpenseResponseDto>> GetAll(CancellationToken ctx);
    }
}