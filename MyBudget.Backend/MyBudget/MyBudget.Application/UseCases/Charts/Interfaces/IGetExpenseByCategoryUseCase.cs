using MyBudget.Domain.Dtos.Charts;

namespace MyBudget.Application.UseCases.Charts.Interfaces
{
    public interface IGetExpenseByCategoryUseCase
    {
        Task<ExpensesByCategoryResponseDto> GetExpensesByCategory(DateTime startDate, DateTime endDate, CancellationToken ctx);
    }
}