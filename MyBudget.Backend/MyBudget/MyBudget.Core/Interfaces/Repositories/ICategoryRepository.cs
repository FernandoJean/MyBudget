namespace MyBudget.Core.Interfaces.Repositories
{
    using MyBudget.Core.Entities;

    public interface ICategoryRepository
    {
        Task InsertCategory(Category category, CancellationToken ctx);
        Task<IEnumerable<Category>> GetAllCategories(CancellationToken ctx);
    }
}
