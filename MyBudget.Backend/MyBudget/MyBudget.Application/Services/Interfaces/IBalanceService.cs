namespace MyBudget.Application.Services.Interfaces
{
    public interface IBalanceService
    {
        Task ValidateSufficientBalance(decimal amount, CancellationToken ctx);

        Task<decimal> CalculateBalanceAfterDebit(decimal amount, CancellationToken ctx);

        Task<decimal> CalculateBalanceAfterCredit(decimal amount, CancellationToken ctx);
    }
}