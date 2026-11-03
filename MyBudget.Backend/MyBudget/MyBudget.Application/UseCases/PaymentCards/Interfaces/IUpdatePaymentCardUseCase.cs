using MyBudget.Domain.Dtos.PaymentCard;

namespace MyBudget.Application.UseCases.PaymentCards.Interfaces
{
    public interface IUpdatePaymentCardUseCase
    {
        Task UpdatePaymentCard(Guid id, UpdatePaymentCardRequestDto dto, CancellationToken ctx);
    }
}