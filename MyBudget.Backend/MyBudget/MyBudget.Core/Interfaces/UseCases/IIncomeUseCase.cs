namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;

    public interface IIncomeUseCase
    {
        Task<Income> Post(CreateIncomeDto createIncomeDto, CancellationToken ctx);
    }
}
