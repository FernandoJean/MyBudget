using MyBudget.Domain.Dtos.Subcategory;

namespace MyBudget.Application.UseCases.Subcategories.Interfaces
{
    public interface IGetSubcategoryByCategoryUseCase
    {
        Task<IEnumerable<SubcategoryResponseDto>> GetSubcategoriesByCategoryId(Guid categoryId, CancellationToken ctx);
    }
}
