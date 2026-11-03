using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.PaymentCards.Interfaces;
using MyBudget.Domain.Dtos.PaymentCard;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.PaymentCards
{
    public sealed class GetAllPaymentCardsUseCase(IPaymentCardRepository paymentCardRepository, ICurrentUserService currentUserService) : IGetAllPaymentCardsUseCase
    {
        private readonly IPaymentCardRepository _paymentCardRepository = paymentCardRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<PaymentCardResponseDto>> GetAllPaymentCardsAsync(CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            return await _paymentCardRepository.GetAllByUserIdAsync(userId, ctx);
        }
    }
}