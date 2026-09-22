using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class UpdateSubcategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IUpdateSubcategoryUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task UpdateSubcategory(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _subcategoryRepository.UpdateAsync(id, userId, updateSubcategoryDto, ctx);

            if (rowsAffected == 0)
            {
                throw new SubcategoryIdNotFoundException(id);
            }

            var allKey = string.Format(CacheKeys.SubcategoryAll, userId);
            var itemKey = string.Format(CacheKeys.SubcategoryById, id, userId);
            var categoryAllKey = string.Format(CacheKeys.CategoryAll, userId);

            _cacheService.InvalidateEntity(allKey, itemKey);
            _cacheService.Remove(categoryAllKey);
        }
    }
}