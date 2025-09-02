namespace MyBudget.Domain.Interfaces.UseCases
{
    using MyBudget.Domain.Dtos;
    using MyBudget.Domain.Dtos.Income;
    using MyBudget.Domain.Entities;

    public interface IIncomeUseCase
    {
        Task<Income> Post(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx);
        Task<IEnumerable<IncomeResponseDto>> GetAll(FilterDateDto filterDateDto, CancellationToken ctx);
        Task Delete(Guid id, CancellationToken ctx);
        Task Put(Guid id, UpdateIncomeDto updateIncomeDto, CancellationToken ctx);
    }
}
