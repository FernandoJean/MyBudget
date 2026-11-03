using MyBudget.Domain.Dtos.PaymentCard;
using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IPaymentCardRepository
    {
        Task<IEnumerable<PaymentCardResponseDto>> GetAllByUserIdAsync(Guid userId, CancellationToken ctx);

        Task<PaymentCardResponseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx);

        Task AddAsync(PaymentCard paymentCard, CancellationToken ctx);

        Task<int> UpdateAsync(Guid id, Guid userId, UpdatePaymentCardRequestDto dto, CancellationToken ctx);

        Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx);
    }
}