using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Incomes
{
    public sealed class GetAllIncomesUseCase(IIncomeRepository incomeRepository, ICurrentUserService currentUserService) : IGetAllIncomesUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<IncomeResponseDto>> GetAllIncomes(FilterDateDto filterDateDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var (startDate, endDate) = DateFilterHelper.BuildDateRange(filterDateDto);

            var expenses = await _incomeRepository.GetAllAsync(userId, startDate, endDate, ctx);

            var expensesDto = expenses.Select(expense => new IncomeResponseDto
            {
                Id = expense.Id,
                TransactionDate = expense.TransactionDate,
                Amount = expense.Amount,
                Description = expense.Description,
            });

            return expensesDto;
        }
    }
}