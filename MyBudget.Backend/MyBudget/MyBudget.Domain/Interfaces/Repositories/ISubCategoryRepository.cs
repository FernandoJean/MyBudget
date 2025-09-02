namespace MyBudget.Domain.Interfaces.Repositories
{
    using MyBudget.Domain.Dtos.Subcategory;
    using MyBudget.Domain.Entities;

    public interface ISubCategoryRepository
    {
        Task InsertSubCategory(SubCategory subCategory, CancellationToken ctx);
        Task<IEnumerable<SubCategory>> GetAll(CancellationToken ctx);
        Task<int> Put(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
    }
}
