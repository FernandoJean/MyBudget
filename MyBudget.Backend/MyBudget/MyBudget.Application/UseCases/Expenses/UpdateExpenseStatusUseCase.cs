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
    public sealed class UpdateExpenseStatusUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, IGetExpenseByIdUseCase getExpenseByIdUseCase, ICreateCashFlowUseCase createCashFlowUseCase, IDeleteCashFlowUseCase deleteCashFlowUseCase, IBalanceService balanceService) : IUpdateExpenseStatusUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IGetExpenseByIdUseCase _getExpenseByIdUseCase = getExpenseByIdUseCase;
        private readonly ICreateCashFlowUseCase _createCashFlowUseCase = createCashFlowUseCase;
        private readonly IDeleteCashFlowUseCase _deleteCashFlowUseCase = deleteCashFlowUseCase;
        private readonly IBalanceService _balanceService = balanceService;

        public async Task UpdateExpenseStatus(Guid id, UpdateStatusRequestDto updateStatusDto, CancellationToken ctx)
        {
            var existingExpense = await _getExpenseByIdUseCase.GetExpensesById(id, ctx);

            if (existingExpense.PaymentStatus == PaymentStatus.Paid)
            {
                await _deleteCashFlowUseCase.DeleteCacheFlow(existingExpense.Id, ctx);
            }

            var rowsAffected = await _expenseRepository.UpdateExpenseStatusAsync(id, updateStatusDto.PaymentStatus, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            if (updateStatusDto.PaymentStatus == PaymentStatus.Paid)
            {
                await _balanceService.ValidateSufficientBalance(existingExpense.Amount, ctx);

                decimal newBalance = await _balanceService.CalculateBalanceAfterDebit(existingExpense.Amount, ctx);

                var cashflow = new CashFlow(existingExpense.Id, FlowType.Expense, existingExpense.Date, existingExpense.Amount, newBalance);

                await _createCashFlowUseCase.CreateCashFlow(cashflow, ctx);
            }

            _cacheService.InvalidateEntity(CacheKeys.Expense, CacheKeys.ExpenseKey, id);
        }
    }
}