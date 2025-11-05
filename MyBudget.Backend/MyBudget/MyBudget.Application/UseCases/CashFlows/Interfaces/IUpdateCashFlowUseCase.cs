namespace MyBudget.Application.UseCases.CashFlows.Interfaces
{
    public interface IUpdateCashFlowUseCase
    {
        Task UpdateCashFlow(Guid id, decimal amount, DateTime date, CancellationToken ctx);
    }
}
