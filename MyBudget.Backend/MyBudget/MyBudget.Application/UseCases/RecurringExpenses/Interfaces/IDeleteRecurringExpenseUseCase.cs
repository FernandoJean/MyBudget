namespace MyBudget.Application.UseCases.RecurringExpenses.Interfaces
{
    public interface IDeleteRecurringExpenseUseCase
    {
        Task DeleteRecurringExpense(Guid id, CancellationToken ctx);
    }
}