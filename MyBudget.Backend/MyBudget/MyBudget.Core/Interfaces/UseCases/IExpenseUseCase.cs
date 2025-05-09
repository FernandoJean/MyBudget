namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;

    public interface IExpenseUseCase
    {
        Task<Expense> Post(ExpenseDto expenseDto, CancellationToken ctx);
    }
}