using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class DeleteExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService) : IDeleteExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task DeleteExpense(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForExpense(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Expense);
        }

        private static string GetCacheKeyForExpense(Guid id) => string.Format(CacheKeys.ExpenseKey, id);
    }
}
