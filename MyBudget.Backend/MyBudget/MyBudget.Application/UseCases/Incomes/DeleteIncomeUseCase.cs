using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Incomes.Exceptions;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Incomes
{
    public sealed class DeleteIncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService, IDeleteCashFlowUseCase deleteCashFlowUseCase, ICurrentUserService currentUserService) : IDeleteIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task DeleteIncome(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _incomeRepository.DeleteAsync(id, userId, ctx);

            if (rowsAffected == 0)
            {
                throw new IncomeIdNotFoundException(id);
            }

            await _deleteCashFlowUseCase.DeleteCacheFlow(id, ctx);

            var allKey = string.Format(CacheKeys.IncomeAll, userId);
            var itemKey = string.Format(CacheKeys.IncomeById, id, userId);

            _cacheService.InvalidateEntity(allKey, itemKey);
        }
    }
}