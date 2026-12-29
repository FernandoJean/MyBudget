using MyBudget.Domain.Dtos.InstallmentPurchase;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IInstallmentPurchaseRepository
    {
        Task AddAsync(InstallmentPurchase purchase, CancellationToken ctx);

        Task<IEnumerable<InstallmentPurchaseResponseDto>> GetAllAsync(Guid userId, CancellationToken ctx);

        Task<InstallmentPurchaseResponseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, Guid userId, UpdateInstallmentPurchaseRequestDto dto, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);
    }
}