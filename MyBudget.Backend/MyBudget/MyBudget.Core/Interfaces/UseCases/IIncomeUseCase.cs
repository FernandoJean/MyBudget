namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos.Income;
    using MyBudget.Core.Entities;

    public interface IIncomeUseCase
    {
        Task<Income> Post(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx);
    }
}
