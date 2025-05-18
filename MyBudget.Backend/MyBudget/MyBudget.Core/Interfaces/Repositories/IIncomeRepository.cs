namespace MyBudget.Core.Interfaces.Repositories
{
    using MyBudget.Core.Entities;

    public interface IIncomeRepository
    {
        Task InsertIncome(Income income, CancellationToken ctx);
    }
}
