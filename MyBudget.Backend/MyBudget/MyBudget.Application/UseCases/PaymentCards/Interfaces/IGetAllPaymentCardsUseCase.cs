using MyBudget.Domain.Dtos.PaymentCard;

namespace MyBudget.Application.UseCases.PaymentCards.Interfaces
{
    public interface IGetAllPaymentCardsUseCase
    {
        Task<IEnumerable<PaymentCardResponseDto>> GetAllPaymentCardsAsync(CancellationToken ctx);
    }
}