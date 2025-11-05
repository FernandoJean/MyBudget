using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.CashFlows.Interfaces
{
    public interface ICreateCashFlowUseCase
    {
        Task CreateCashFlow(CashFlow cashFlow, CancellationToken ctx);
    }
}
