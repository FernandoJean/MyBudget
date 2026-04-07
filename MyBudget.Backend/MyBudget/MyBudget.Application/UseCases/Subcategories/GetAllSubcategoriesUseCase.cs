using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class GetAllSubcategoriesUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IGetAllSubcategoriesUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<SubcategoryResponseDto>> GetAllSubcategories(CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cacheKey = string.Format(CacheKeys.SubcategoryAll, userId);

            var cached = _cacheService.Get<IEnumerable<SubcategoryResponseDto>>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var subcategories = await _subcategoryRepository.GetAllAsync(userId, ctx);

            var subcategoryDto = subcategories.Select(subcategory => new SubcategoryResponseDto
            {
                Id = subcategory.Id,
                Name = subcategory.Name,
                CategoryId = subcategory.CategoryId,
                CategoryName = subcategory.CategoryName ?? string.Empty
            });

            return subcategoryDto;
        }
    }
}