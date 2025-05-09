namespace MyBudget.Core.Interfaces.Repositories
{
    using MyBudget.Core.Entities;

    public interface IExpenseRepository
    {
        Task InsertExpense(Expense expense, CancellationToken ctx);
    }
}