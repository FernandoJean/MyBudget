using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.PaymentCards.Exceptions;
using MyBudget.Application.UseCases.PaymentCards.Interfaces;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.PaymentCards
{
    public sealed class DeletePaymentCardUseCase(IPaymentCardRepository paymentCardRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IDeletePaymentCardUseCase
    {
        private readonly IPaymentCardRepository _paymentCardRepository = paymentCardRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task DeletePaymentCard(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _paymentCardRepository.DeleteAsync(id, userId, ctx);

            if (rowsAffected == 0)
            {
                throw new PaymentCardIdNotFoundException(id);
            }

            var allKey = string.Format(CacheKeys.PaymentCardAll, userId);
            var itemKey = string.Format(CacheKeys.PaymentCardById, id, userId);

            _cacheService.Remove(itemKey);
            _cacheService.Remove(allKey);
        }
    }
}