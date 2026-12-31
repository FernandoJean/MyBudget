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
    public sealed class UpdateExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, IGetExpenseByIdUseCase getExpenseByIdUseCase, ICreateCashFlowUseCase createCashFlowUseCase, IDeleteCashFlowUseCase deleteCashFlowUseCase, IBalanceService balanceService, ICurrentUserService currentUserService) : IUpdateExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetExpenseByIdUseCase _getExpenseByIdUseCase = getExpenseByIdUseCase;
        private readonly ICreateCashFlowUseCase _createCashFlowUseCase = createCashFlowUseCase;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;
        private readonly IBalanceService _balanceService = balanceService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task UpdateExpense(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            bool isCardPayment = updateExpenseDto.PaymentMethod == PaymentMethod.CreditCard || updateExpenseDto.PaymentMethod == PaymentMethod.DebitCard;

            if (isCardPayment && !updateExpenseDto.PaymentCardId.HasValue)
            {
                throw new PaymentCardRequiredException();
            }

            var existingExpense = await _getExpenseByIdUseCase.GetExpensesById(id, ctx);

            bool statusChanged = existingExpense.PaymentStatus != updateExpenseDto.PaymentStatus;
            bool dateChanged = existingExpense.TransactionDate != updateExpenseDto.TransactionDate;
            bool amountChanged = existingExpense.Amount != updateExpenseDto.Amount;

            var allKey = CacheKeys.ExpenseAll;
            var formattedAllKey = string.Format(CacheKeys.ExpenseAll, userId);
            var itemKey = string.Format(CacheKeys.ExpenseById, id, userId);

            if (!statusChanged && !dateChanged && !amountChanged)
            {
                await UpdateValidExpense(id, userId, updateExpenseDto, ctx);

                _cacheService.Remove(itemKey);
                _cacheService.Remove(allKey);
                _cacheService.Remove(formattedAllKey);
                return;
            }

            if (updateExpenseDto.PaymentStatus == PaymentStatus.Paid)
            {
                var alreadyDebited = existingExpense.PaymentStatus == PaymentStatus.Paid ? existingExpense.Amount : 0;
                var amountToDebit = updateExpenseDto.Amount - alreadyDebited;

                if (amountToDebit > 0)
                {
                    await _balanceService.ValidateSufficientBalance(amountToDebit, ctx);
                }
            }

            if (existingExpense.PaymentStatus == PaymentStatus.Paid)
            {
                await _deleteCashFlowUseCase.DeleteCacheFlow(existingExpense.Id, ctx);
            }

            await UpdateValidExpense(id, userId, updateExpenseDto, ctx);

            if (updateExpenseDto.PaymentStatus == PaymentStatus.Paid)
            {
                await _balanceService.ValidateSufficientBalance(updateExpenseDto.Amount, ctx);

                decimal newBalance = await _balanceService.CalculateBalanceAfterDebit(updateExpenseDto.Amount, ctx);

                var cashflow = new CashFlow(userId, existingExpense.Id, FlowType.Expense, updateExpenseDto.TransactionDate, updateExpenseDto.Amount, newBalance);

                await _createCashFlowUseCase.CreateCashFlow(cashflow, ctx);
            }

            _cacheService.Remove(itemKey);
            _cacheService.Remove(allKey);
            _cacheService.Remove(formattedAllKey);
        }

        private async Task UpdateValidExpense(Guid id, Guid userId, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.UpdateAsync(id, userId, updateExpenseDto, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }
        }
    }
}