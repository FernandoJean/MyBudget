using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.CashFlows
{
    public sealed class CreateCashFlowUseCase(ICashFlowRepository cashFlowRepository, ICacheService cacheService) : ICreateCashFlowUseCase
    {
        private readonly ICashFlowRepository _cashFlowRepository = cashFlowRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task CreateCashFlow(CashFlow cashFlow, CancellationToken ctx)
        {
            var affectedCashFlows = await _cashFlowRepository.GetCashFlowsAfterAsync(cashFlow.Date, ctx);

            if(affectedCashFlows is not null)
            {
                decimal delta;

                if (cashFlow.FlowType == FlowType.Income)
                {
                    delta = cashFlow.Amount;
                }
                else
                {
                    delta = -cashFlow.Amount;
                }

                foreach (var cf in affectedCashFlows)
                {
                    cf.SetBalanceAfter(delta);
                    await _cashFlowRepository.UpdateCashFlowAsync(cf, ctx);
                }

                await _cashFlowRepository.AddAsync(cashFlow, ctx);
            }

            _cacheService.Remove(CacheKeys.CashFlow);
        }
    }
}
