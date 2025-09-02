namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IDeleteExpenseUseCase
    {
        Task DeleteExpense(Guid id, CancellationToken ctx);
    }
}
