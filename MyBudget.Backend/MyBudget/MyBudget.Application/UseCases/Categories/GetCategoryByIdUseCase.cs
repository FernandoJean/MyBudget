using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class GetCategoryByIdUseCase(ICategoryRepository categoryRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IGetCategoryByIdUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<Category> GetCategoryById(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cacheKey = string.Format(CacheKeys.CategoryById, id, userId);

            var cached = _cacheService.Get<Category>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var category = await _categoryRepository.GetByIdAsync(id, userId, ctx) ?? throw new CategoryIdNotFoundException(id);

            _cacheService.Set(cacheKey, category);

            return category;
        }
    }
}