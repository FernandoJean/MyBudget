namespace MyBudget.Domain.UseCases
{
    using MyBudget.Domain.Dtos.Subcategory;
    using MyBudget.Domain.Entities;
    using MyBudget.Domain.Exceptions.Repositories;
    using MyBudget.Domain.Exceptions.SubCategory;
    using MyBudget.Domain.Helpers;
    using MyBudget.Domain.Interfaces.Repositories;
    using MyBudget.Domain.Interfaces.Services;
    using MyBudget.Domain.Interfaces.UseCases;

    public sealed class SubCategoryUseCase : ISubCategoryUseCase
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly ICacheService _cacheService;

        public SubCategoryUseCase(ISubCategoryRepository subCategoryRepository, ICacheService cacheService)
        {
            _subCategoryRepository = subCategoryRepository;
            _cacheService = cacheService;
        }

        public async Task<SubCategory> Post(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx)
        {
            var subCategory = new SubCategory(createSubCategoryDto.Name, createSubCategoryDto.CategoryId);

            try
            {
                await _subCategoryRepository.InsertSubCategory(subCategory, ctx);
            }
            catch (DuplicateEntryException)
            {
                throw new SubCategoryAlreadyExistsException(subCategory.Name);
            }

            _cacheService.Remove(CacheKeys.SubCategoryKey);

            return subCategory;
        }

        public async Task<IEnumerable<SubcategoryResponseDto>> GetAll(CancellationToken ctx)
        {
            var subcategories = await _subCategoryRepository.GetAll(ctx);

            var subcategoryDto = subcategories.Select(subcategory => new SubcategoryResponseDto
            {
                Id = subcategory.Id,
                Name = subcategory.Name,
                CategoryId = subcategory.CategoryId,
                CategoryName = subcategory.CategoryName
            });

            return subcategoryDto;
        }

        public async Task Put(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            var rowsAffected = await _subCategoryRepository.Put(id, updateSubcategoryDto, ctx);

            if (rowsAffected == 0)
            {
                throw new SubcategoryIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForSubcategory(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.SubCategory);
        }

        public async Task Delete(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _subCategoryRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new SubcategoryIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForSubcategory(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.SubCategory);
        }

        private static string GetCacheKeyForSubcategory(Guid id) => string.Format(CacheKeys.SubCategoryKey, id);
    }
}
