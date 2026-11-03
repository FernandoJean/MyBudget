using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.PaymentCards.Interfaces;
using MyBudget.Domain.Dtos.PaymentCard;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.PaymentCards
{
    public sealed class CreatePaymentCardUseCase(IPaymentCardRepository paymentCardRepository, ICacheService cacheService, ICurrentUserService currentUserService) : ICreatePaymentCardUseCase
    {
        private readonly IPaymentCardRepository _paymentCardRepository = paymentCardRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<CreatePaymentCardResponseDto> CreatePaymentCard(CreatePaymentCardRequestDto createPaymentCardDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var paymentCard = new PaymentCard(userId, createPaymentCardDto.Name, createPaymentCardDto.Color);

            await _paymentCardRepository.AddAsync(paymentCard, ctx);

            var cardKey = string.Format(CacheKeys.PaymentCardAll, userId);
            _cacheService.Remove(cardKey);

            return new CreatePaymentCardResponseDto
            {
                Id = paymentCard.Id
            };
        }
    }
}