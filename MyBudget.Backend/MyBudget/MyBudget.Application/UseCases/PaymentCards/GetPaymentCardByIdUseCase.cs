using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.PaymentCards.Exceptions;
using MyBudget.Application.UseCases.PaymentCards.Interfaces;
using MyBudget.Domain.Dtos.PaymentCard;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.PaymentCards
{
    public sealed class GetPaymentCardByIdUseCase(IPaymentCardRepository paymentCardRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IGetPaymentCardByIdUseCase
    {
        private readonly IPaymentCardRepository _paymentCardRepository = paymentCardRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<PaymentCardResponseDto> GetPaymentCardById(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cacheKey = string.Format(CacheKeys.PaymentCardById, id, userId);

            var cached = _cacheService.Get<PaymentCardResponseDto>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var card = await _paymentCardRepository.GetByIdAsync(id, userId, ctx) ?? throw new PaymentCardIdNotFoundException(id);

            _cacheService.Set(cacheKey, card);

            return card;
        }
    }
}