namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Interfaces.Repositories;
    using MyBudget.Core.Interfaces.UseCases;
    using System.Threading;

    public sealed class ExpenseUseCase : IExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository;

        public ExpenseUseCase(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task<Expense> Post(ExpenseDto expenseDto, CancellationToken ctx)
        {
            var expense = new Expense(expenseDto.Date, expenseDto.Amount, expenseDto.Description);

            await _expenseRepository.InsertExpense(expense, ctx);
            return expense;
        }
    }
}
