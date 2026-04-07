using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ISubcategoryRepository
    {
        Task AddAsync(SubCategory subCategory, CancellationToken ctx);

        Task<IEnumerable<SubCategory>> GetAllAsync(Guid userId, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, Guid userId, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<IEnumerable<SubcategoryResponseDto>> GetSubcategoryByCategoryIdAsync(Guid categoryId, Guid userId, CancellationToken ctx);
    }
}