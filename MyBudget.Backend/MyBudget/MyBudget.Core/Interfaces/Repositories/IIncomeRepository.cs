namespace MyBudget.Core.Interfaces.Repositories
{
    using MyBudget.Core.Entities;

    public interface IIncomeRepository
    {
        Task InsertIncome(Income income, CancellationToken ctx);
        Task<IEnumerable<Income>> GetAllIncomes(DateTime? startDate, DateTime? endDate, CancellationToken ctx);
        Task<int> Delete(Guid id, CancellationToken ctx);
    }
}
