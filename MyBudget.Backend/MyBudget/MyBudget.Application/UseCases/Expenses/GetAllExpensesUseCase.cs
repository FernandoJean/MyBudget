using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class GetAllExpensesUseCase(IExpenseRepository expenseRepository) : IGetAllExpensesUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;

        public async Task<IEnumerable<ExpenseResponseDto>> GetAllExpenses(FilterDateDto filterDateDto, CancellationToken ctx)
        {
            var (startDate, endDate) = DateFilterHelper.BuildDateRange(filterDateDto);

            var expenses = await _expenseRepository.GetAllExpenses(startDate, endDate, ctx);

            var expensesDto = expenses.Select(expense => new ExpenseResponseDto
            {
                Id = expense.Id,
                Date = expense.Date,
                Amount = expense.Amount,
                Description = expense.Description,
                PaymentStatus = expense.PaymentStatus,
                SubCategoryId = expense.SubCategoryId,
                SubCategoryName = expense.SubCategoryName ?? string.Empty,
                Observation = expense.Observation
            });

            return expensesDto;
        }
    }
}
