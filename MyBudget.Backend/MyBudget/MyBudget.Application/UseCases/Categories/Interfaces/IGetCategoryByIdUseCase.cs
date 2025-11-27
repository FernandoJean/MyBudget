using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.Categories.Interfaces
{
    public interface IGetCategoryByIdUseCase
    {
        Task<Category> GetCategoryById(Guid id, CancellationToken ctx);
    }
}
