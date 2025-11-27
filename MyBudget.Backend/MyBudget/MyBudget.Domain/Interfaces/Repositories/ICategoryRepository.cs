using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task AddAsync(Category category, CancellationToken ctx);

        Task<IEnumerable<Category>> GetAllAsync(CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx);

        Task<Category?> GetByIdAsync(Guid id, CancellationToken ctx);
    }
}