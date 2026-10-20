using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.RecurringExpenses.Exceptions;
using MyBudget.Application.UseCases.RecurringExpenses.Interfaces;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.RecurringExpenses
{
    public sealed class DeleteRecurringExpenseUseCase(
        IRecurringExpenseRepository recurringExpenseRepository,
        ICacheService cacheService,
        ICurrentUserService currentUserService) : IDeleteRecurringExpenseUseCase
    {
        private readonly IRecurringExpenseRepository _recurringExpenseRepository = recurringExpenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task DeleteRecurringExpense(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _recurringExpenseRepository.DeleteAsync(id, userId, ctx);

            if (rowsAffected == 0)
            {
                throw new RecurringExpenseIdNotFoundException(id);
            }

            var allKey = string.Format(CacheKeys.RecurringExpenseAll, userId);
            var itemKey = string.Format(CacheKeys.RecurringExpenseById, id, userId);

            _cacheService.Remove(itemKey);
            _cacheService.Remove(allKey);
        }
    }
}