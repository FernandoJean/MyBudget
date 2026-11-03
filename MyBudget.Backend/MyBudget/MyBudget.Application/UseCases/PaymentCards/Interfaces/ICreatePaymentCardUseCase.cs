using MyBudget.Domain.Dtos.PaymentCard;

namespace MyBudget.Application.UseCases.PaymentCards.Interfaces
{
    public interface ICreatePaymentCardUseCase
    {
        Task<CreatePaymentCardResponseDto> CreatePaymentCard(CreatePaymentCardRequestDto dto, CancellationToken ctx);
    }
}