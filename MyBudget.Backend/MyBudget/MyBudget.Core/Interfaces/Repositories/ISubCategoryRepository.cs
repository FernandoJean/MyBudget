namespace MyBudget.Core.Interfaces.Repositories
{
    using MyBudget.Core.Entities;

    public interface ISubCategoryRepository
    {
        Task InsertSubCategory(SubCategory subCategory, CancellationToken ctx);

        Task<IEnumerable<SubCategory>> GetAll(CancellationToken ctx);
    }
}
