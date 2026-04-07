using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class DeleteExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, IDeleteCashFlowUseCase deleteCashFlowUseCase, ICurrentUserService currentUserService) : IDeleteExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task DeleteExpense(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var rowsAffected = await _expenseRepository.DeleteAsync(id, userId, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            await _deleteCashFlowUseCase.DeleteCacheFlow(id, ctx);

            var allKey = string.Format(CacheKeys.ExpenseAll, userId);
            var itemKey = string.Format(CacheKeys.ExpenseById, id, userId);

            _cacheService.InvalidateEntity(allKey, itemKey);
        }
    }
}