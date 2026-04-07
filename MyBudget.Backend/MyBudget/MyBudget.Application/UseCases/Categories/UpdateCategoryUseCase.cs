using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class UpdateCategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IUpdateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task UpdateCategory(Guid id, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _categoryRepository.UpdateAsync(id, userId, updateCategoryDto, ctx);

            if (rowsAffected == 0)
            {
                throw new CategoryIdNotFoundException(id);
            }

            var allKey = string.Format(CacheKeys.CategoryAll, userId);
            var itemKey = string.Format(CacheKeys.CategoryById, id, userId);

            _cacheService.InvalidateEntity(allKey, itemKey);
        }
    }
}