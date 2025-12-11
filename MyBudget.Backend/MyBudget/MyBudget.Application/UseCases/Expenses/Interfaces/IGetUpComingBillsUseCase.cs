using MyBudget.Domain.Dtos.Expense;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IGetUpComingBillsUseCase
    {
        Task<IEnumerable<GetUpComingBillsDto>> GetUpComingBills(CancellationToken ctx);
    }
}