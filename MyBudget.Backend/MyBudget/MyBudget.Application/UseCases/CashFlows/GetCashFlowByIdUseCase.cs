using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Exceptions;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.CashFlows
{
    public sealed class GetCashFlowByIdUseCase(ICashFlowRepository cashFlowRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IGetCashFlowByIdUseCase
    {
        private readonly ICashFlowRepository _cashFlowRepository = cashFlowRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<CashFlow> GetCashFlowById(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cacheKey = string.Format(CacheKeys.CashFlowById, id, userId);

            var cached = _cacheService.Get<CashFlow>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var cashFlow = await _cashFlowRepository.GetCashFlowByIdAsync(id, userId, ctx) ?? throw new CashFlowIdNotFoundException(id);

            _cacheService.Set(cacheKey, cashFlow);

            return cashFlow;
        }
    }
}