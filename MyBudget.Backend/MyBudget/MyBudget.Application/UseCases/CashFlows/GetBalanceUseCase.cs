using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.CashFlows
{
    public sealed class GetBalanceUseCase(ICashFlowRepository cashFlowRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IGetBalanceUseCase
    {
        private readonly ICashFlowRepository _cashFlowRepository = cashFlowRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<decimal> GetBalance(CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cacheKey = string.Format(CacheKeys.CashFlowAll, userId);

            var cached = _cacheService.Get<decimal?>(cacheKey);

            if (cached.HasValue)
            {
                return cached.Value;
            }

            var balance = await _cashFlowRepository.GetBalanceAsync(userId, ctx);

            _cacheService.Set(cacheKey, balance);

            return balance;
        }
    }
}