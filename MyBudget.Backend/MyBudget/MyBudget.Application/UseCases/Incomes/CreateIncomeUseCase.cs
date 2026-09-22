using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Incomes
{
    public sealed class CreateIncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService, ICreateCashFlowUseCase cashFlowUseCase, IBalanceService balanceService, ICurrentUserService currentUserService) : ICreateIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICreateCashFlowUseCase _cashFlowUseCase = cashFlowUseCase;
        private readonly IBalanceService _balanceService = balanceService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IncomeResponseDto> CreateIncome(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var income = new Income(userId, createIncomeDto.TransactionDate, createIncomeDto.Description, createIncomeDto.Amount);

            await _incomeRepository.AddAsync(income, ctx);

            decimal newBalance = await _balanceService.CalculateBalanceAfterCredit(income.Amount, ctx);

            var cashFlow = new CashFlow(userId, income.Id, 0, income.TransactionDate, income.Amount, newBalance);

            await _cashFlowUseCase.CreateCashFlow(cashFlow, ctx);

            var incomeKey = string.Format(CacheKeys.IncomeAll, userId);
            var cashFlowKey = string.Format(CacheKeys.CashFlowAll, userId);

            _cacheService.Remove(incomeKey);
            _cacheService.Remove(cashFlowKey);

            return new IncomeResponseDto
            {
                Id = income.Id,
                TransactionDate = income.TransactionDate,
                Description = income.Description,
                Amount = income.Amount
            };
        }
    }
}