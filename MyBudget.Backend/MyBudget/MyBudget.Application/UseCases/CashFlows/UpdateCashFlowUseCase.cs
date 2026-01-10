using MyBudget.Application.UseCases.CashFlows.Exceptions;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.CashFlows
{
    public class UpdateCashFlowUseCase(ICashFlowRepository cashFlowRepository, IGetCashFlowByIdUseCase getCashFlowByIdUseCase, ICacheService cacheService) : IUpdateCashFlowUseCase
    {
        private readonly ICashFlowRepository _cashFlowRepository = cashFlowRepository;
        private readonly IGetCashFlowByIdUseCase _getCashFlowByIdUseCase = getCashFlowByIdUseCase;
        private readonly ICacheService _cacheService = cacheService;

        public async Task UpdateCashFlow(Guid id, decimal amount, DateTime date, CancellationToken ctx)
        {
            var cashFlow = await _getCashFlowByIdUseCase.GetCashFlowById(id, ctx);

            var oldAmount = cashFlow.Amount;
            var delta = amount - oldAmount;

            cashFlow.SetAmount(amount);
            cashFlow.SetDate(date);
            cashFlow.SetBalanceAfter(delta);

            var rowsAffected = await _cashFlowRepository.UpdateCashFlowAsync(cashFlow, ctx);

            if (rowsAffected == 0)
            {
                throw new CashFlowIdNotFoundException(id);
            }

            var affectedCashFlows = await _cashFlowRepository.GetCashFlowsAfterAsync(cashFlow.Date, ctx);
            
            foreach (var cf in affectedCashFlows)
            {
                cf.SetBalanceAfter(delta);
                await _cashFlowRepository.UpdateCashFlowAsync(cf, ctx);
            }

            _cacheService.InvalidateEntity(CacheKeys.CashFlow, CacheKeys.CashFlowKey, id);
        }
    }
}
