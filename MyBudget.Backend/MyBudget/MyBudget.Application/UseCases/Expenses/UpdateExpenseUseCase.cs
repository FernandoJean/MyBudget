using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Extensions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class UpdateExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, IGetExpenseByIdUseCase getExpenseByIdUseCase, ICreateCashFlowUseCase createCashFlowUseCase, IDeleteCashFlowUseCase deleteCashFlowUseCase, IBalanceService balanceService) : IUpdateExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetExpenseByIdUseCase _getExpenseByIdUseCase = getExpenseByIdUseCase;
        private readonly ICreateCashFlowUseCase _createCashFlowUseCase = createCashFlowUseCase;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;
        private readonly IBalanceService _balanceService = balanceService;

        public async Task UpdateExpense(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            var existingExpense = await _getExpenseByIdUseCase.GetExpensesById(id, ctx);

            bool statusChanged = existingExpense.PaymentStatus != updateExpenseDto.PaymentStatus;
            bool dateChanged = existingExpense.Date != updateExpenseDto.Date;
            bool amountChanged = existingExpense.Amount != updateExpenseDto.Amount;

            if(!statusChanged && !dateChanged && !amountChanged)
            {
                await UpdateValidExpense(id, updateExpenseDto, ctx);
                _cacheService.InvalidateEntity(CacheKeys.Expense, CacheKeys.ExpenseKey, id);
                return;
            }

            if(existingExpense.PaymentStatus == PaymentStatus.Paid)
            {
                await _deleteCashFlowUseCase.DeleteCacheFlow(existingExpense.Id, ctx);
            }

            await UpdateValidExpense(id, updateExpenseDto, ctx);

            if (updateExpenseDto.PaymentStatus == PaymentStatus.Paid)
            {
                await _balanceService.ValidateSufficientBalance(updateExpenseDto.Amount, ctx);

                decimal newBalance = await _balanceService.CalculateBalanceAfterDebit(updateExpenseDto.Amount, ctx);
                
                var cashflow = new CashFlow(existingExpense.Id, FlowType.Expense, updateExpenseDto.Date, updateExpenseDto.Amount, newBalance);

                await _createCashFlowUseCase.CreateCashFlow(cashflow, ctx);
            }

            _cacheService.InvalidateEntity(CacheKeys.Expense, CacheKeys.ExpenseKey, id);
        }

        private async Task UpdateValidExpense(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.UpdateAsync(id, updateExpenseDto, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }
        }
    }
}
