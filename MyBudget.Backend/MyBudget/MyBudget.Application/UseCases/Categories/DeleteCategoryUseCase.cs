using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class DeleteCategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService) : IDeleteCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task DeleteCategory(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _categoryRepository.DeleteAsync(id, ctx);

            if (rowsAffected == 0)
            {
                throw new CategoryIdNotFoundException(id);
            }

            _cacheService.InvalidateEntity(CacheKeys.Category, CacheKeys.CategoryKey, id);
        }
    }
}
