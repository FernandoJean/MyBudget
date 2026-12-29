using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class DeleteExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, IDeleteCashFlowUseCase deleteCashFlowUseCase, ICurrentUserService currentUserService, IGetExpenseByIdUseCase getExpenseByIdUseCase) : IDeleteExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IGetExpenseByIdUseCase _getExpenseByIdUseCase = getExpenseByIdUseCase;

        public async Task DeleteExpense(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var existingExpense = await _getExpenseByIdUseCase.GetExpensesById(id, ctx);

            if (existingExpense.InstallmentPurchaseId.HasValue)
            {
                throw new InstallmentExpenseDeletionException();
            }

            var rowsAffected = await _expenseRepository.DeleteAsync(id, userId, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            if (existingExpense.PaymentStatus == PaymentStatus.Paid)
            {
                await _deleteCashFlowUseCase.DeleteCacheFlow(id, ctx);
            }

            var allKey = string.Format(CacheKeys.ExpenseAll, userId);
            var itemKey = string.Format(CacheKeys.ExpenseById, id, userId);
            var cashFlowKey = string.Format(CacheKeys.CashFlowAll, userId);

            _cacheService.InvalidateEntity(allKey, itemKey);
            _cacheService.Remove(cashFlowKey);
        }
    }
}