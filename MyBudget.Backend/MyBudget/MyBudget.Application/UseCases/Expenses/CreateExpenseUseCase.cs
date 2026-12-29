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
    public sealed class CreateExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService, ICreateCashFlowUseCase createCashFlowUseCase, IBalanceService balanceService, ICurrentUserService currentUserService) : ICreateExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ICreateCashFlowUseCase _createCashFlowUseCase = createCashFlowUseCase;
        private readonly IBalanceService _balanceService = balanceService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<CreateExpenseResponseDto> CreateExpense(CreateExpenseRequestDto createExpenseDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            bool isCardPayment = createExpenseDto.PaymentMethod == PaymentMethod.CreditCard || createExpenseDto.PaymentMethod == PaymentMethod.DebitCard;

            if (isCardPayment && !createExpenseDto.PaymentCardId.HasValue)
            {
                throw new PaymentCardRequiredException();
            }

            var expense = new Expense(userId, createExpenseDto.TransactionDate, createExpenseDto.Amount, createExpenseDto.Description, createExpenseDto.PaymentStatus, createExpenseDto.PaymentMethod, createExpenseDto.SubCategoryId, createExpenseDto.Observation, createExpenseDto.DueDate, createExpenseDto.PaymentCardId)
            {
                InstallmentPurchaseId = createExpenseDto.InstallmentPurchaseId,
                InstallmentNumber = createExpenseDto.InstallmentNumber
            };

            if (expense.PaymentStatus == PaymentStatus.Paid)
            {
                await _balanceService.ValidateSufficientBalance(expense.Amount, ctx);
            }

            await _expenseRepository.AddAsync(expense, ctx);

            if (expense.PaymentStatus == PaymentStatus.Paid)
            {
                decimal newBalance = await _balanceService.CalculateBalanceAfterDebit(expense.Amount, ctx);

                var cashflow = new CashFlow(userId, expense.Id, FlowType.Expense, expense.TransactionDate, expense.Amount, newBalance);

                await _createCashFlowUseCase.CreateCashFlow(cashflow, ctx);
            }

            var expenseKey = string.Format(CacheKeys.ExpenseAll, userId);
            var cashFlowKey = string.Format(CacheKeys.CashFlowAll, userId);

            _cacheService.Remove(expenseKey);
            _cacheService.Remove(cashFlowKey);

            return new CreateExpenseResponseDto
            {
                Id = expense.Id
            };
        }
    }
}