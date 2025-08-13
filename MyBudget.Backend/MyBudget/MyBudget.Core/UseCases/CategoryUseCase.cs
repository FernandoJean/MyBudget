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
    using System.Collections.Generic;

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

        public async Task<IEnumerable<CategoryResponseDto>> GetAll(CancellationToken ctx)
        {
            var categories = await _categoryRepository.GetAllCategories(ctx);

            var categoriesDto = categories.Select(category => new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            });

            return categoriesDto;
        }

        public async Task Delete(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _categoryRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new CategoryIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForCategory(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Category);
        }

        public async Task Put(Guid id, UpdateCategoryDto updateCategoryDto, CancellationToken ctx)
        {
            var rowsAffected = await _categoryRepository.Put(id, updateCategoryDto, ctx);

            if (rowsAffected == 0)
            {
                throw new CategoryIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForCategory(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Category);
        }

        private static string GetCacheKeyForCategory(Guid id) => string.Format(CacheKeys.CategoryKey, id);
    }
}
