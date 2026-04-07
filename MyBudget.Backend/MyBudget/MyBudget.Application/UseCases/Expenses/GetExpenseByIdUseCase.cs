using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class GetExpenseByIdUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, ICurrentUserService currentUserService) : IGetExpenseByIdUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<Expense> GetExpensesById(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var cacheKey = string.Format(CacheKeys.ExpenseById, id, userId);

            var cached = _cacheService.Get<Expense>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var expense = await _expenseRepository.GetByIdAsync(id, userId, ctx) ?? throw new ExpenseIdNotFoundException(id);

            _cacheService.Set(cacheKey, expense);

            return expense;
        }
    }
}