namespace MyBudget.Application.UseCases.RecurringExpenses.Interfaces
{
    public interface IEnsureRecurringExpensesForMonthUseCase
    {
        Task EnsureForMonthAsync(int year, int month, CancellationToken ctx);
    }
}