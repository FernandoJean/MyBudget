using MyBudget.Domain.Dtos.PaymentCard;

namespace MyBudget.Application.UseCases.PaymentCards.Interfaces
{
    public interface IGetPaymentCardByIdUseCase
    {
        Task<PaymentCardResponseDto> GetPaymentCardById(Guid id, CancellationToken ctx);
    }
}