namespace MyBudget.Application.UseCases.CashFlows.Interfaces
{
    public interface IGetBalanceUseCase
    {
        Task<decimal> GetBalance(CancellationToken ctx);
    }
}
