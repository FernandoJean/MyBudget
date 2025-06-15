namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos.Category;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Exceptions.Category;
    using MyBudget.Core.Exceptions.Repositories;
    using MyBudget.Core.Helpers;
    using MyBudget.Core.Interfaces.Repositories;
    using MyBudget.Core.Interfaces.Services;
    using MyBudget.Core.Interfaces.UseCases;

    public sealed class CategoryUseCase : ICategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICacheService _cacheService;

        public CategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService)
        {
            _categoryRepository = categoryRepository;
            _cacheService = cacheService;
        }

        public async Task<Category> Post(CreateCategoryRequestDto createCategoryDto, CancellationToken ctx)
        {
            var category = new Category(createCategoryDto.Name);

            try
            {
                await _categoryRepository.InsertCategory(category, ctx);
            }
            catch (DuplicateEntryException)
            {
                throw new CategoryAlreadyExistsException(category.Name);
            }


            _cacheService.Remove(CacheKeys.Category);

            return category;
        }
    }
}
