namespace MyBudget.Application.UseCases.CashFlows.Interfaces
{
    public interface IUpdateCashFlowUseCase
    {
        Task UpdateCashFlow(Guid id, double amount, DateTime date, CancellationToken ctx);
    }
}
