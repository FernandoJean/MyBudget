using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Incomes
{
    public sealed class GetAllIncomesUseCase(IIncomeRepository incomeRepository) : IGetAllIncomesUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;

        public async Task<IEnumerable<IncomeResponseDto>> GetAllIncomes(FilterDateDto filterDateDto, CancellationToken ctx)
        {
            var (startDate, endDate) = DateFilterHelper.BuildDateRange(filterDateDto);

            var expenses = await _incomeRepository.GetAllIncomes(startDate, endDate, ctx);

            var expensesDto = expenses.Select(expense => new IncomeResponseDto
            {
                Id = expense.Id,
                Date = expense.Date,
                Amount = expense.Amount,
                Description = expense.Description,
            });

            return expensesDto;
        }
    }
}
