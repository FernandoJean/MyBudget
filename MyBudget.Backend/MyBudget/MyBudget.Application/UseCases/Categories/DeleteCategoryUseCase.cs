using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class DeleteCategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService) : IDeleteCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task DeleteCategory(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _categoryRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new CategoryIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForCategory(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Category);
        }

        private static string GetCacheKeyForCategory(Guid id) => string.Format(CacheKeys.CategoryKey, id);
    }
}
