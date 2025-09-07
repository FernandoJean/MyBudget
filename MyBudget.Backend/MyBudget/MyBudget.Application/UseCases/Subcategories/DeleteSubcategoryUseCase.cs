using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class DeleteSubcategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService) : IDeleteSubcategoryUseCase
    {
        private readonly ISubcategoryRepository _subCategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task DeleteSubcategory(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _subCategoryRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new SubcategoryIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForSubcategory(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.SubCategory);
        }

        private static string GetCacheKeyForSubcategory(Guid id) => string.Format(CacheKeys.SubCategoryKey, id);
    }
}
