using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class GetAllExpensesUseCase(IExpenseRepository expenseRepository, ICurrentUserService currentUserService) : IGetAllExpensesUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<ExpenseResponseDto>> GetAllExpenses(FilterDateDto filterDateDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var (startDate, endDate) = DateFilterHelper.BuildDateRange(filterDateDto);

            var expenses = await _expenseRepository.GetAllAsync(userId, startDate, endDate, ctx);

            var expensesDto = expenses.Select(expense => new ExpenseResponseDto
            {
                Id = expense.Id,
                TransactionDate = expense.TransactionDate,
                Amount = expense.Amount,
                Description = expense.Description,
                PaymentStatus = expense.PaymentStatus,
                PaymentMethod = expense.PaymentMethod,
                PaymentCardId = expense.PaymentCardId,
                SubcategoryId = expense.SubcategoryId,
                SubcategoryName = expense.SubcategoryName ?? string.Empty,
                Observation = expense.Observation,
                DueDate = expense.DueDate,
                InstallmentPurchaseId = expense.InstallmentPurchaseId,
                InstallmentNumber = expense.InstallmentNumber
            });

            return expensesDto;
        }
    }
}