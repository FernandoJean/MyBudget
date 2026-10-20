using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.RecurringExpenses.Interfaces;
using MyBudget.Domain.Dtos.RecurringExpense;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.RecurringExpenses
{
    public sealed class GetAllRecurringExpensesUseCase(
        IRecurringExpenseRepository recurringExpenseRepository,
        ICacheService cacheService,
        ICurrentUserService currentUserService) : IGetAllRecurringExpensesUseCase
    {
        private readonly IRecurringExpenseRepository _recurringExpenseRepository = recurringExpenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<RecurringExpenseResponseDto>> GetAll(CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cacheKey = string.Format(CacheKeys.RecurringExpenseAll, userId);

            var cached = _cacheService.Get<IEnumerable<RecurringExpenseResponseDto>>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var recurringExpenses = await _recurringExpenseRepository.GetAllActiveByUserIdAsync(userId, ctx);

            var result = recurringExpenses.Select(re => new RecurringExpenseResponseDto(
                re.Id,
                re.Title,
                re.AmountType,
                re.BaseAmount,
                re.DueDay,
                re.IsActive,
                re.SubCategoryId,
                re.Observation
            )).ToList();

            _cacheService.Set(cacheKey, result);

            return result;
        }
    }
}