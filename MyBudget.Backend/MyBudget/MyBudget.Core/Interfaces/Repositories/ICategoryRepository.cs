namespace MyBudget.Core.Interfaces.Repositories
{
    using MyBudget.Core.Dtos.Category;
    using MyBudget.Core.Entities;

    public interface ICategoryRepository
    {
        Task InsertCategory(Category category, CancellationToken ctx);
        Task<IEnumerable<Category>> GetAllCategories(CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
        Task<int> Put(Guid id, UpdateCategoryDto updateCategoryDto, CancellationToken ctx);
    }
}
