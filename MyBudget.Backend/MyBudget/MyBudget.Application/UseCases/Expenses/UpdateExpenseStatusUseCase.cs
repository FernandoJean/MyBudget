using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class UpdateExpenseStatusUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, IGetExpenseByIdUseCase getExpenseByIdUseCase, ICreateCashFlowUseCase createCashFlowUseCase, IDeleteCashFlowUseCase deleteCashFlowUseCase, IBalanceService balanceService, ICurrentUserService currentUserService) : IUpdateExpenseStatusUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetExpenseByIdUseCase _getExpenseByIdUseCase = getExpenseByIdUseCase;
        private readonly ICreateCashFlowUseCase _createCashFlowUseCase = createCashFlowUseCase;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;
        private readonly IBalanceService _balanceService = balanceService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task UpdateExpenseStatus(Guid id, UpdateStatusRequestDto updateStatusDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var existingExpense = await _getExpenseByIdUseCase.GetExpensesById(id, ctx);

            if (existingExpense.PaymentStatus == updateStatusDto.PaymentStatus)
            {
                return;
            }

            if (updateStatusDto.PaymentStatus == PaymentStatus.Paid)
            {
                await _balanceService.ValidateSufficientBalance(existingExpense.Amount, ctx);
            }

            if (existingExpense.PaymentStatus == PaymentStatus.Paid)
            {
                await _deleteCashFlowUseCase.DeleteCacheFlow(existingExpense.Id, ctx);
            }

            var rowsAffected = await _expenseRepository.UpdateExpenseStatusAsync(id, userId, updateStatusDto.PaymentStatus, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            if (updateStatusDto.PaymentStatus == PaymentStatus.Paid)
            {
                decimal newBalance = await _balanceService.CalculateBalanceAfterDebit(existingExpense.Amount, ctx);

                var cashflow = new CashFlow(userId, existingExpense.Id, FlowType.Expense, existingExpense.TransactionDate, existingExpense.Amount, newBalance);

                await _createCashFlowUseCase.CreateCashFlow(cashflow, ctx);
            }

            var allKey = CacheKeys.ExpenseAll;
            var formattedAllKey = string.Format(CacheKeys.ExpenseAll, userId);
            var itemKey = string.Format(CacheKeys.ExpenseById, id, userId);

            _cacheService.Remove(itemKey);
            _cacheService.Remove(allKey);
            _cacheService.Remove(formattedAllKey);
        }
    }
}