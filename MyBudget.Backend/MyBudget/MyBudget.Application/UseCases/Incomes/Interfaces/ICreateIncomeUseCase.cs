using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.Incomes.Interfaces
{
    public interface ICreateIncomeUseCase
    {
        Task<IncomeResponseDto> CreateIncome(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx);
    }
}
