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
    public sealed class CreateIncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService, ICreateCashFlowUseCase cashFlowUseCase, IBalanceService balanceService) : ICreateIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICreateCashFlowUseCase _cashFlowUseCase = cashFlowUseCase;
        private readonly IBalanceService _balanceService = balanceService;

        public async Task<IncomeResponseDto> CreateIncome(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx)
        {
            var income = new Income(createIncomeDto.Date, createIncomeDto.Description, createIncomeDto.Amount);

            await _incomeRepository.AddAsync(income, ctx);

            decimal newBalance = await _balanceService.CalculateBalanceAfterCredit(income.Amount, ctx);

            var cashFlow = new CashFlow(income.Id, 0, income.Date, income.Amount, newBalance);

            await _cashFlowUseCase.CreateCashFlow(cashFlow, ctx);

            _cacheService.Remove(CacheKeys.Income);

            return new IncomeResponseDto
            {
                Id = income.Id,
                Date = income.Date,
                Description = income.Description,
                Amount = income.Amount
            };
        }
    }
}