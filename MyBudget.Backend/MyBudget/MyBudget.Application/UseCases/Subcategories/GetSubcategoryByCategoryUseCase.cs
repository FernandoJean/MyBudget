using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class GetSubcategoryByCategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService, IGetCategoryByIdUseCase getCategoryByIdUseCase) : IGetSubcategoryByCategoryUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetCategoryByIdUseCase _getCategoryByIdUseCase = getCategoryByIdUseCase;

        public async Task<IEnumerable<SubcategoryResponseDto>> GetSubcategoriesByCategoryId(Guid categoryId, CancellationToken ctx)
        {
            var existingCategory = await _getCategoryByIdUseCase.GetCategoryById(categoryId, ctx);

            var cacheKey = string.Format(CacheKeys.SubCategoryByCategory, existingCategory.Id);

            var cached = _cacheService.Get<IEnumerable<SubcategoryResponseDto>>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var subcategories = await _subcategoryRepository.GetSubcategoryByCategoryIdAsync(categoryId, ctx);

            var response = subcategories.Select(s => new SubcategoryResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                CategoryId = s.CategoryId,
                CategoryName = s.Name,
            }).ToList();

            _cacheService.Set(cacheKey, response);

            return response;
        }
    }
}
