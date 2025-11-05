namespace MyBudget.Application.UseCases.CashFlows.Interfaces
{
    public interface IGetBalanceUseCase
    {
        Task<double> GetBalance(CancellationToken ctx);
    }
}
