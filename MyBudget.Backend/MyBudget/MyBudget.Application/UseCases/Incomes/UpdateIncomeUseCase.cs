using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Incomes.Exceptions;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Incomes
{
    public sealed class UpdateIncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService, IUpdateCashFlowUseCase updateCashFlowUseCase) : IUpdateIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IUpdateCashFlowUseCase _updateCashFlowUseCase = updateCashFlowUseCase;

        public async Task UpdateIncome(Guid id, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx)
        {
            var rowsAffected = await _incomeRepository.UpdateAsync(id, updateIncomeDto, ctx);

            if (rowsAffected == 0)
            {
                throw new IncomeIdNotFoundException(id);
            }

            await _updateCashFlowUseCase.UpdateCashFlow(id, updateIncomeDto.Amount, updateIncomeDto.Date, ctx);

            _cacheService.InvalidateEntity(CacheKeys.Income, CacheKeys.IncomeKey, id);
        }
    }
}