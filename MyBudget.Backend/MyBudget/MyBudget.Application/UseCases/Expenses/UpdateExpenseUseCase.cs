using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class UpdateExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService) : IUpdateExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task UpdateExpense(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.Put(id, updateExpenseDto, ctx);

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
