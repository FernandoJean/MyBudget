using MyBudget.Application.UseCases.CashFlows.Exceptions;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.CashFlows
{
    public sealed class DeleteCashFlowUseCase(ICashFlowRepository cashFlowRepository, ICacheService cacheService, IGetCashFlowByIdUseCase getCashFlowByIdUseCase) : IDeleteCashFlowUseCase
    {
        private readonly ICashFlowRepository _cashFlowRepository = cashFlowRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetCashFlowByIdUseCase _getCashFlowByIdUseCase = getCashFlowByIdUseCase;

        public async Task DeleteCacheFlow(Guid id, CancellationToken ctx)
        {
            var cashFlow = await _getCashFlowByIdUseCase.GetCashFlowById(id, ctx);
            
            var rowsAffected = await _cashFlowRepository.DeleteAsync(id, ctx);

            if (rowsAffected == 0)
            {
                throw new CashFlowIdNotFoundException(id);
            }

            var affectedCashFlows = await _cashFlowRepository.GetCashFlowsAfterAsync(cashFlow.Date, ctx);

            if (affectedCashFlows is not null)
            {
                decimal delta;

                if (cashFlow.FlowType == FlowType.Income)
                {
                    delta = -cashFlow.Amount;
                }
                else
                {
                    delta = cashFlow.Amount;
                }

                foreach (var cf in affectedCashFlows)
                {
                    cf.SetBalanceAfter(delta);
                    await _cashFlowRepository.UpdateCashFlowAsync(cf, ctx);
                }
            }

            _cacheService.InvalidateEntity(CacheKeys.CashFlow, CacheKeys.CashFlowKey, id);
        }
    }
}
