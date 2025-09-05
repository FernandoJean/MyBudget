using MyBudget.Domain.Dtos.Category;

namespace MyBudget.Application.UseCases.Categories.Interfaces
{
    public interface IGetAllCategoriesUseCase
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllCategories(CancellationToken ctx);
    }
}
