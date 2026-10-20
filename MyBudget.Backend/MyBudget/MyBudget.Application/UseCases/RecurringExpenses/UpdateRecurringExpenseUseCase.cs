using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.RecurringExpenses.Exceptions;
using MyBudget.Application.UseCases.RecurringExpenses.Interfaces;
using MyBudget.Domain.Dtos.RecurringExpense;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.RecurringExpenses
{
    public sealed class UpdateRecurringExpenseUseCase(
        IRecurringExpenseRepository recurringExpenseRepository,
        ICacheService cacheService,
        ICurrentUserService currentUserService) : IUpdateRecurringExpenseUseCase
    {
        private readonly IRecurringExpenseRepository _recurringExpenseRepository = recurringExpenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task UpdateAsync(Guid id, UpdateRecurringExpenseRequestDto updateDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var existingExpense = await _recurringExpenseRepository.GetByIdAsync(id, userId, ctx)
                ?? throw new RecurringExpenseIdNotFoundException(id);

            existingExpense.Update(
                updateDto.Title,
                updateDto.SubCategoryId,
                updateDto.AmountType,
                updateDto.BaseAmount,
                updateDto.DueDay,
                updateDto.Observation,
                updateDto.IsActive
            );

            await UpdateValidRecurringExpense(existingExpense, ctx);

            var allKey = string.Format(CacheKeys.RecurringExpenseAll, userId);
            var itemKey = string.Format(CacheKeys.RecurringExpenseById, id, userId);

            _cacheService.Remove(itemKey);
            _cacheService.Remove(allKey);
        }

        private async Task UpdateValidRecurringExpense(Domain.Entities.RecurringExpense recurringExpense, CancellationToken ctx)
        {
            var rowsAffected = await _recurringExpenseRepository.UpdateAsync(recurringExpense, ctx);

            if (rowsAffected == 0)
            {
                throw new RecurringExpenseIdNotFoundException(recurringExpense.Id);
            }
        }
    }
}