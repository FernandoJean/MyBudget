using MyBudget.Domain.Dtos.Charts;

namespace MyBudget.Application.UseCases.Charts.Interfaces
{
    public interface IGetExpenseBySubcategoryUseCase
    {
        Task<ExpensesBySubcategoryResponseDto> GetExpensesBySubcategory(DateTime startDate, DateTime endDate, CancellationToken ctx);
    }
}
