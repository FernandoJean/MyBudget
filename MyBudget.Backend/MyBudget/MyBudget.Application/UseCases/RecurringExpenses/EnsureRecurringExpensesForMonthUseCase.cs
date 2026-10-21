using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.RecurringExpenses.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.RecurringExpenses
{
    public sealed class EnsureRecurringExpensesForMonthUseCase(
        IRecurringExpenseRepository recurringExpenseRepository,
        IExpenseRepository expenseRepository,
        ICurrentUserService currentUserService,
        ICacheService cacheService) : IEnsureRecurringExpensesForMonthUseCase
    {
        private readonly IRecurringExpenseRepository _recurringExpenseRepository = recurringExpenseRepository;
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly ICacheService _cacheService = cacheService;

        public async Task EnsureForMonthAsync(int year, int month, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var activeRules = await _recurringExpenseRepository.GetAllActiveByUserIdAsync(userId, ctx);
            if (!activeRules.Any())
            {
                return;
            }

            var materializedIds = await _expenseRepository.GetMaterializedRecurringIdsAsync(userId, year, month, ctx);

            var pendingRules = activeRules.Where(r => !materializedIds.Contains(r.Id)).ToList();
            if (pendingRules.Count == 0)
            {
                return;
            }

            foreach (var rule in pendingRules)
            {
                decimal amount = rule.BaseAmount;

                if (rule.AmountType == AmountType.Variable)
                {
                    var average = await _recurringExpenseRepository.GetMovingAverageAmountAsync(rule.Id, 3, ctx);
                    if (average > 0)
                    {
                        amount = average;
                    }
                }

                var daysInMonth = DateTime.DaysInMonth(year, month);
                var targetDay = Math.Min(rule.DueDay, daysInMonth);
                var dueDate = new DateTime(year, month, targetDay, 0, 0, 0, DateTimeKind.Utc);

                var expense = new Expense(
                    userId: userId,
                    date: dueDate,
                    amount: amount,
                    description: rule.Title,
                    paymentStatus: PaymentStatus.Unpaid,
                    paymentMethod: PaymentMethod.Pix,
                    subcategoryId: rule.SubCategoryId,
                    observation: rule.Observation,
                    dueDate: dueDate,
                    recurringExpenseId: rule.Id
                );

                await _expenseRepository.AddAsync(expense, ctx);
            }

            var expenseKey = string.Format(CacheKeys.ExpenseAll, userId);
            _cacheService.Remove(expenseKey);
        }
    }
}