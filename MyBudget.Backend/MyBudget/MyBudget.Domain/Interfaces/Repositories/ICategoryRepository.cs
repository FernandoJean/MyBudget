using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task AddAsync(Category category, CancellationToken ctx);

        Task<IEnumerable<Category>> GetAllAsync(Guid userId, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, Guid userId, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx);

        Task<Category?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx);
    }
}