using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class GetAllCategoriesUseCase(ICategoryRepository categoryRepository, ICacheService cacheService) : IGetAllCategoriesUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<IEnumerable<CategoryResponseDto>> GetAllCategories(CancellationToken ctx)
        {
            var cacheKey = CacheKeys.Category;

            var cached = _cacheService.Get<IEnumerable<CategoryResponseDto>>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var categories = await _categoryRepository.GetAllAsync(ctx);

            var categoriesDto = categories.Select(category => new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                SubCategoryCount = category.SubCategoryCount
            });

            _cacheService.Set(cacheKey, categoriesDto);

            return categoriesDto;
        }
    }
}