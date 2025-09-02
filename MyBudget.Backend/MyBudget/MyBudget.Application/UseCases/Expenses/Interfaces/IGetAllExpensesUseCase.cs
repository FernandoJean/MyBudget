using MyBudget.Domain.Dtos;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IGetAllExpensesUseCase
    {
        Task<IEnumerable<ExpenseResponseDto>> GetAllExpenses(FilterDateDto filterDateDto, CancellationToken ctx);
    }
}
