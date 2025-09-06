using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class UpdateSubcategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService) : IUpdateSubcategoryUseCase
    {
        private readonly ISubcategoryRepository _subCategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task UpdateSubcategory(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            var rowsAffected = await _subCategoryRepository.Put(id, updateSubcategoryDto, ctx);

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
