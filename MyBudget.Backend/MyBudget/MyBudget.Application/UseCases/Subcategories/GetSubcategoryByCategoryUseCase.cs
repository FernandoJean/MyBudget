using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class GetSubcategoryByCategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService, IGetCategoryByIdUseCase getCategoryByIdUseCase, ICurrentUserService currentUserService) : IGetSubcategoryByCategoryUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetCategoryByIdUseCase _getCategoryByIdUseCase = getCategoryByIdUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<CategoryWithSubcategoriesDto> GetSubcategoriesByCategoryId(Guid categoryId, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var existingCategory = await _getCategoryByIdUseCase.GetCategoryById(categoryId, ctx);

            var cacheKey = string.Format(CacheKeys.SubCategoryByCategory, existingCategory.Id, userId);

            var cached = _cacheService.Get<CategoryWithSubcategoriesDto>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var subcategories = await _subcategoryRepository.GetSubcategoryByCategoryIdAsync(categoryId, userId, ctx);

            var items = subcategories.Select(s => new SubcategoryListItemDto
            {
                Id = s.Id,
                Name = s.Name
            }).ToList();

            var response = new CategoryWithSubcategoriesDto
            {
                Id = existingCategory.Id,
                Name = existingCategory.Name,
                Subcategories = items
            };

            _cacheService.Set(cacheKey, response);

            return response;
        }
    }
}