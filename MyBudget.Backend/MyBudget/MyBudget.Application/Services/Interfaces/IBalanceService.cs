namespace MyBudget.Application.Services.Interfaces
{
    public interface IBalanceService
    {
        Task ValidateSufficientBalance(double amount, CancellationToken ctx);
        Task<double> CalculateBalanceAfterDebit(double amount, CancellationToken ctx);
        Task<double> CalculateBalanceAfterCredit(double amount, CancellationToken ctx);
    }
}
