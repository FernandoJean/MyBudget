using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Exceptions;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.CashFlows
{
    public sealed class DeleteCashFlowUseCase(ICashFlowRepository cashFlowRepository, ICacheService cacheService, IGetCashFlowByIdUseCase getCashFlowByIdUseCase, ICurrentUserService currentUserService) : IDeleteCashFlowUseCase
    {
        private readonly ICashFlowRepository _cashFlowRepository = cashFlowRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetCashFlowByIdUseCase _getCashFlowByIdUseCase = getCashFlowByIdUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task DeleteCacheFlow(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cashFlow = await _getCashFlowByIdUseCase.GetCashFlowById(id, ctx);

            var rowsAffected = await _cashFlowRepository.DeleteAsync(id, userId, ctx);

            if (rowsAffected == 0)
            {
                throw new CashFlowIdNotFoundException(id);
            }

            var affectedCashFlows = await _cashFlowRepository.GetCashFlowsAfterAsync(userId, cashFlow.TransactionDate, ctx);

            if (affectedCashFlows is not null)
            {
                decimal delta = cashFlow.FlowType == FlowType.Income ? -cashFlow.Amount : cashFlow.Amount;

                foreach (var cf in affectedCashFlows)
                {
                    cf.SetBalanceAfter(delta);
                    await _cashFlowRepository.UpdateCashFlowAsync(cf, ctx);
                }
            }

            var itemKey = string.Format(CacheKeys.CashFlowById, id, userId);
            _cacheService.Remove(itemKey);

            var key = string.Format(CacheKeys.CashFlowAll, userId);
            _cacheService.Remove(key);
        }
    }
}