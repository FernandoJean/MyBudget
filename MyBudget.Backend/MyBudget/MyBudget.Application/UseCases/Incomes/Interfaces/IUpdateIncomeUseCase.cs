using MyBudget.Domain.Dtos.Income;

namespace MyBudget.Application.UseCases.Incomes.Interfaces
{
    public interface IUpdateIncomeUseCase
    {
        Task UpdateIncome(Guid id, UpdateIncomeRequestDto updateIncomeDto, CancellationToken ctx);
    }
}
