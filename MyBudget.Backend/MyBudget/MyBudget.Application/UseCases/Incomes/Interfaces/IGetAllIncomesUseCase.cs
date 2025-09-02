using MyBudget.Domain.Dtos;
using MyBudget.Domain.Dtos.Income;

namespace MyBudget.Application.UseCases.Incomes.Interfaces
{
    public interface IGetAllIncomesUseCase
    {
        Task<IEnumerable<IncomeResponseDto>> GetAllIncomes(FilterDateDto filterDateDto, CancellationToken ctx);
    }
}
