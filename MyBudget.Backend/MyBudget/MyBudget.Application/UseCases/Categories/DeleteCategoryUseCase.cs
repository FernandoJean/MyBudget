using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class DeleteCategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IDeleteCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task DeleteCategory(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _categoryRepository.DeleteAsync(id, userId, ctx);

            if (rowsAffected == 0)
            {
                throw new CategoryIdNotFoundException(id);
            }

            var allKey = string.Format(CacheKeys.CategoryAll, userId);
            var itemKey = string.Format(CacheKeys.CategoryById, id, userId);

            _cacheService.Remove(itemKey);
            _cacheService.Remove(allKey);
        }
    }
}