namespace MyBudget.Application.UseCases.CashFlows.Interfaces
{
    public interface IDeleteCashFlowUseCase
    {
        Task DeleteCacheFlow(Guid id, CancellationToken ctx);
    }
}
