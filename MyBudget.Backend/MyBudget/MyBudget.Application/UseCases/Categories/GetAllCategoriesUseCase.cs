using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Categories
{
    public sealed class GetAllCategoriesUseCase(ICategoryRepository categoryRepository) : IGetAllCategoriesUseCase
    {
        private readonly ICategoryRepository categoryRepository = categoryRepository;

        public async Task<IEnumerable<CategoryResponseDto>> GetAllCategories(CancellationToken ctx)
        {
            var categories = await categoryRepository.GetAllCategories(ctx);

            var categoriesDto = categories.Select(category => new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            });

            return categoriesDto;
        }
    }
}
