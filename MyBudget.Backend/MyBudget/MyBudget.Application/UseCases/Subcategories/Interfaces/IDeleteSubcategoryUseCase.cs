namespace MyBudget.Application.UseCases.Subcategories.Interfaces
{
    public interface IDeleteSubcategoryUseCase
    {
        Task DeleteSubcategory(Guid id, CancellationToken ctx);
    }
}
