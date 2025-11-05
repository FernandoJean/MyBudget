using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.CashFlows.Interfaces
{
    public interface IGetCashFlowByIdUseCase
    {
        Task<CashFlow> GetCashFlowById(Guid id, CancellationToken ctx);
    }
}
