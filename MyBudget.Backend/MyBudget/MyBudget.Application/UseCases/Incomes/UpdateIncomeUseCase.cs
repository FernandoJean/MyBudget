using MyBudget.Application.Services.Interfaces;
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
    public sealed class UpdateIncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService, IUpdateCashFlowUseCase updateCashFlowUseCase, ICurrentUserService currentUserService) : IUpdateIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IUpdateCashFlowUseCase _updateCashFlowUseCase = updateCashFlowUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task UpdateIncome(Guid id, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _incomeRepository.UpdateAsync(id, userId, updateIncomeDto, ctx);

            if (rowsAffected == 0)
            {
                throw new IncomeIdNotFoundException(id);
            }

            await _updateCashFlowUseCase.UpdateCashFlow(id, updateIncomeDto.Amount, updateIncomeDto.TransactionDate, ctx);

            var allKey = string.Format(CacheKeys.IncomeAll, userId);
            var itemKey = string.Format(CacheKeys.IncomeById, id, userId);
            _cacheService.InvalidateEntity(allKey, itemKey);
        }
    }
}