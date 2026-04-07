using MyBudget.Application.Services.Interfaces;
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
    public sealed class CreateCategoryUseCase(ICategoryRepository categoryRepository, ICacheService cacheService, ICurrentUserService currentUserService) : ICreateCategoryUseCase
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<CategoryResponseDto> CreateCategory(CreateCategoryRequestDto createCategoryDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var category = new Category(userId, createCategoryDto.Name);

            try
            {
                await _categoryRepository.AddAsync(category, ctx);
            }
            catch (DuplicateEntryException)
            {
                throw new CategoryAlreadyExistsException(category.Name);
            }

            _cacheService.Remove(CacheKeys.CategoryAll);
            _cacheService.Remove(string.Format(CacheKeys.CategoryAll, userId));

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
    }
}