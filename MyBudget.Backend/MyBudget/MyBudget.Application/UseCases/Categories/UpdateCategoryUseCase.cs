using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class UpdateCategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService) : IUpdateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task UpdateCategory(Guid id, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx)
        {
            var rowsAffected = await _categoryRepository.UpdateAsync(id, updateCategoryDto, ctx);

            if (rowsAffected == 0)
            {
                throw new CategoryIdNotFoundException(id);
            }

            _cacheService.InvalidateEntity(CacheKeys.Category, CacheKeys.CategoryKey, id);
        }
    }
}
