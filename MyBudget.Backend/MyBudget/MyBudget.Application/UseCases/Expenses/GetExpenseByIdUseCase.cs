using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class GetExpenseByIdUseCase(IExpenseRepository expenseRepository, ICacheService cacheService) : IGetExpenseByIdUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<Expense> GetExpensesById(Guid id, CancellationToken ctx)
        {
            var cacheKey = string.Format(CacheKeys.ExpenseKey, id);

            var cached = _cacheService.Get<Expense>(cacheKey);

            if (cached is not null)
            {
                return cached;
            }

            var expense = await _expenseRepository.GetByIdAsync(id, ctx) ?? throw new ExpenseIdNotFoundException(id);

            _cacheService.Set(cacheKey, expense);

            return expense;
        }
    }
}
