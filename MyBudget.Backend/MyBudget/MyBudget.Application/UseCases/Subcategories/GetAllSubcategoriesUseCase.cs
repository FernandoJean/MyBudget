using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Subcategories
{
    public sealed class GetAllSubcategoriesUseCase(ISubcategoryRepository subcategoryRepository) : IGetAllSubcategoriesUseCase
    {
        private readonly ISubcategoryRepository _subcategoryRepository = subcategoryRepository;

        public async Task<IEnumerable<SubcategoryResponseDto>> GetAllSubcategories(CancellationToken ctx)
        {
            var subcategories = await _subcategoryRepository.GetAllAsync(ctx);

            var subcategoryDto = subcategories.Select(subcategory => new SubcategoryResponseDto
            {
                Id = subcategory.Id,
                Name = subcategory.Name,
                CategoryId = subcategory.CategoryId,
                CategoryName = subcategory.CategoryName ?? string.Empty
            });

            return subcategoryDto;
        }
    }
}
