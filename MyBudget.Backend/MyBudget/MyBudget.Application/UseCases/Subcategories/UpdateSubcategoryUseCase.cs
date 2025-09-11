using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class UpdateSubcategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService) : IUpdateSubcategoryUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task UpdateSubcategory(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            var rowsAffected = await _subcategoryRepository.UpdateAsync(id, updateSubcategoryDto, ctx);

            if (rowsAffected == 0)
            {
                throw new SubcategoryIdNotFoundException(id);
            }

            _cacheService.InvalidateEntity(CacheKeys.Subcategory, CacheKeys.SubcategoryKey, id);
        }
    }
}
