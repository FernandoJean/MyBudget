using MyBudget.Application.UseCases.Incomes.Exceptions;
using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Incomes
{
    public sealed class DeleteIncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService) : IDeleteIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task DeleteIncome(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _incomeRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new IncomeIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForIncome(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Income);
        }

        private static string GetCacheKeyForIncome(Guid id) => string.Format(CacheKeys.IncomeKey, id);
    }
}
