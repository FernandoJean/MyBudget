namespace MyBudget.Application.UseCases.Categories.Interfaces
{
    public interface IDeleteCategoryUseCase
    {
        Task DeleteCategory(Guid id, CancellationToken ctx);
    }
}
