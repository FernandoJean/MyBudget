using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task InsertCategory(Category category, CancellationToken ctx);
        Task<IEnumerable<Category>> GetAllCategories(CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
        Task<int> Put(Guid id, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx);
    }
}
