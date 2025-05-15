namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Exceptions.Category;
    using MyBudget.Core.Exceptions.Repositories;
    using MyBudget.Core.Helpers;
    using MyBudget.Core.Interfaces.Repositories;
    using MyBudget.Core.Interfaces.Services;
    using MyBudget.Core.Interfaces.UseCases;

    public sealed class SubCategoryUseCase : ISubCategoryUseCase
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly ICacheService _cacheService;

        public SubCategoryUseCase(ISubCategoryRepository subCategoryRepository, ICacheService cacheService)
        {
            _subCategoryRepository = subCategoryRepository;
            _cacheService = cacheService;
        }

        public async Task<SubCategory> Post(CreateSubCategoryDto createSubCategoryDto, CancellationToken ctx)
        {
            var subCategory = new SubCategory(createSubCategoryDto.Name, createSubCategoryDto.CategoryId);

            try
            {
                await _subCategoryRepository.InsertSubCategory(subCategory, ctx);
            }
            catch (DuplicateEntryException)
            {
                throw new CategoryAlreadyExistsException(subCategory.Name);
            }

            _cacheService.Remove(CacheKeys.SubCategoryKey);

            return subCategory;
        }
    }
}
