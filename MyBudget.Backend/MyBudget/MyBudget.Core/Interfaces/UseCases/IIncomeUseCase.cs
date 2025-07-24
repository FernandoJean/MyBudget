namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Dtos.Income;
    using MyBudget.Core.Entities;

    public interface IIncomeUseCase
    {
        Task<Income> Post(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx);
        Task<IEnumerable<IncomeResponseDto>> GetAll(FilterDateDto filterDateDto, CancellationToken ctx);
        Task Delete(Guid id, CancellationToken ctx);
        Task Put(Guid id, UpdateIncomeDto updateIncomeDto, CancellationToken ctx);
    }
}
