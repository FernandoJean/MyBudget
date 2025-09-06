using MyBudget.Domain.Dtos.Subcategory;

namespace MyBudget.Application.UseCases.Subcategories.Interfaces
{
    public interface IGetAllSubcategoriesUseCase
    {
        Task<IEnumerable<SubcategoryResponseDto>> GetAllSubcategories(CancellationToken ctx);
    }
}
