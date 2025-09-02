namespace MyBudget.Domain.Interfaces.Repositories
{
    using MyBudget.Domain.Dtos.Income;
    using MyBudget.Domain.Entities;

    public interface IIncomeRepository
    {
        Task InsertIncome(Income income, CancellationToken ctx);
        Task<IEnumerable<Income>> GetAllIncomes(DateTime? startDate, DateTime? endDate, CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
        Task<int> Put(Guid id, UpdateIncomeDto updateIncomeDto, CancellationToken ctx);
    }
}
