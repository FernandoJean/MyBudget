using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.RecurringExpenses.Interfaces;
using MyBudget.Domain.Dtos.RecurringExpense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.RecurringExpenses
{
    public sealed class CreateRecurringExpenseUseCase(
        IRecurringExpenseRepository recurringExpenseRepository,
        IExpenseRepository expenseRepository,
        ICurrentUserService currentUserService,
        ICacheService cacheService) : ICreateRecurringExpenseUseCase
    {
        private readonly IRecurringExpenseRepository _recurringExpenseRepository = recurringExpenseRepository;
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<CreateRecurringExpenseResponseDto> CreateRecurringExpense(CreateRecurringExpenseRequestDto requestDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var recurringExpense = new RecurringExpense(
                userId,
                requestDto.SubCategoryId,
                requestDto.Title,
                requestDto.AmountType,
                requestDto.BaseAmount,
                requestDto.DueDay,
                requestDto.Observation
            );

            await _recurringExpenseRepository.AddAsync(recurringExpense, ctx);

            var today = DateTime.UtcNow;
            var daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            var validDueDay = Math.Min(requestDto.DueDay, daysInMonth);
            var dueDate = new DateTime(today.Year, today.Month, validDueDay, 0, 0, 0, DateTimeKind.Utc);

            var initialExpense = new Expense(
                userId: userId,
                date: today,
                amount: requestDto.BaseAmount,
                description: requestDto.Title,
                paymentStatus: PaymentStatus.Unpaid,
                paymentMethod: PaymentMethod.Pix,
                subcategoryId: requestDto.SubCategoryId,
                observation: requestDto.Observation,
                dueDate: dueDate,
                recurringExpenseId: recurringExpense.Id
            );

            await _expenseRepository.AddAsync(initialExpense, ctx);

            var recurringKey = string.Format(CacheKeys.RecurringExpenseAll, userId);
            var expenseKey = string.Format(CacheKeys.ExpenseAll, userId);

            _cacheService.Remove(recurringKey);
            _cacheService.Remove(expenseKey);

            return new CreateRecurringExpenseResponseDto
            {
                Id = recurringExpense.Id
            };
        }
    }
}