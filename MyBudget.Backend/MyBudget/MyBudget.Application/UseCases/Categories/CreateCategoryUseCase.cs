using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class CreateCategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService) : ICreateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<CategoryResponseDto> CreateCategory(CreateCategoryRequestDto createCategoryDto, CancellationToken ctx)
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

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
    }
}
