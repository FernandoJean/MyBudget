using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface ISubcategoryRepository
    {
        Task AddAsync(SubCategory subCategory, CancellationToken ctx);

        Task<IEnumerable<SubCategory>> GetAllAsync(CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, CancellationToken ctx);

        Task<IEnumerable<SubcategoryResponseDto>> GetSubcategoryByCategoryIdAsync(Guid categoryId, CancellationToken ctx);
    }
}