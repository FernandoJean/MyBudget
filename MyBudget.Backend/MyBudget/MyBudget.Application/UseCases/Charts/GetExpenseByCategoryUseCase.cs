using MyBudget.Application.UseCases.Charts.Interfaces;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Charts
{
    public sealed class GetExpenseByCategoryUseCase(IExpenseRepository expenseRepository) : IGetExpenseByCategoryUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;

        public async Task<ExpensesByCategoryResponseDto> GetExpensesByCategory(DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            var result = await _expenseRepository.GetExpensesByCategoryAsync(startDate, endDate, ctx);

            return new ExpensesByCategoryResponseDto
            {
                StartDate = startDate,
                EndDate = endDate,
                Categories = result
            };
        }
    }
}