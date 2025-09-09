using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Expense;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IGetAllExpensesUseCase
    {
        Task<IEnumerable<ExpenseResponseDto>> GetAllExpenses(FilterDateDto filterDateDto, CancellationToken ctx);
    }
}
