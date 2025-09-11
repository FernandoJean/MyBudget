using MyBudget.Domain.Dtos.Income;

namespace MyBudget.Application.UseCases.Incomes.Interfaces
{
    public interface ICreateIncomeUseCase
    {
        Task<IncomeResponseDto> CreateIncome(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx);
    }
}
