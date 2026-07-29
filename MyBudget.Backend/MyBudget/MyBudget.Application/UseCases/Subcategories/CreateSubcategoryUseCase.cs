using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class CreateSubcategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService, ICurrentUserService currentUserService, IGetCategoryByIdUseCase getCategoryByIdUseCase) : ICreateSubcategoryUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IGetCategoryByIdUseCase _getCategoryByIdUseCase = getCategoryByIdUseCase;

        public async Task<SubcategoryResponseDto> CreateSubcategory(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var subCategory = new SubCategory(userId, createSubCategoryDto.Name, createSubCategoryDto.CategoryId);

            try
            {
                await _subcategoryRepository.AddAsync(subCategory, ctx);
            }
            catch (DuplicateEntryException)
            {
                throw new SubcategoryAlreadyExistsException(subCategory.Name);
            }

            var cacheKey = string.Format(CacheKeys.SubcategoryAll, userId);
            _cacheService.Remove(cacheKey);

            var byCategoryKey = string.Format(CacheKeys.SubCategoryByCategory, subCategory.CategoryId, userId);
            _cacheService.Remove(byCategoryKey);

            var categoryAllKey = string.Format(CacheKeys.CategoryAll, userId);
            _cacheService.Remove(categoryAllKey);

            var category = await _getCategoryByIdUseCase.GetCategoryById(subCategory.CategoryId, ctx);

            return new SubcategoryResponseDto
            {
                Id = subCategory.Id,
                Name = subCategory.Name,
                CategoryId = subCategory.CategoryId,
                CategoryName = category.Name,
            };
        }
    }
}