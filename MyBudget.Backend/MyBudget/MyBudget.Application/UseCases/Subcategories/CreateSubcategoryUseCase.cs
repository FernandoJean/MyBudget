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
    public sealed class CreateSubcategoryUseCase(ISubcategoryRepository subcategoryRepository, ICacheService cacheService) : ICreateSubcategoryUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<SubcategoryResponseDto> CreateSubcategory(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx)
        {
            var subCategory = new SubCategory(createSubCategoryDto.Name, createSubCategoryDto.CategoryId);

            try
            {
                await _subcategoryRepository.InsertSubCategory(subCategory, ctx);
            }
            catch (DuplicateEntryException)
            {
                throw new SubcategoryAlreadyExistsException(subCategory.Name);
            }

            _cacheService.Remove(CacheKeys.SubcategoryKey);

            return new SubcategoryResponseDto
            {
                Id = subCategory.Id,
                Name = subCategory.Name,
                CategoryId = subCategory.CategoryId,
            };
        }
    }
}
