using MyBudget.Application.UseCases.Charts.Interfaces;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Charts
{
    public sealed class GetExpenseBySubcategoryUseCase(IExpenseRepository expenseRepository) : IGetExpenseBySubcategoryUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;

        public async Task<ExpensesBySubcategoryResponseDto> GetExpensesBySubcategory(DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            var result = await _expenseRepository.GetExpensesBySubcategoryAsync(startDate, endDate, ctx);

            return new ExpensesBySubcategoryResponseDto
            {
                StartDate = startDate,
                EndDate = endDate,
                Subcategories = result
            };
        }
    }
}