using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class GetCategoryByIdUseCase(ICategoryRepository  categoryRepository, ICacheService cacheService) : IGetCategoryByIdUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<Category> GetCategoryById(Guid id, CancellationToken ctx)
        {
            var cacheKey = string.Format(CacheKeys.CategoryKey, id);

            var cached = _cacheService.Get<Category>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var expense = await _categoryRepository.GetByIdAsync(id, ctx) ?? throw new CategoryIdNotFoundException(id);

            _cacheService.Set(cacheKey, expense);

            return expense;
        }
    }
}
