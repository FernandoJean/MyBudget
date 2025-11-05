using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class DeleteExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, IDeleteCashFlowUseCase deleteCashFlowUseCase) : IDeleteExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;

        public async Task DeleteExpense(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.DeleteAsync(id, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            await _deleteCashFlowUseCase.DeleteCacheFlow(id, ctx);
            _cacheService.InvalidateEntity(CacheKeys.Expense, CacheKeys.ExpenseKey, id);
        }
    }
}