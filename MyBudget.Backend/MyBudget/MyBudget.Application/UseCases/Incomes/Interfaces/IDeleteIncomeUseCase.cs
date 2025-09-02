namespace MyBudget.Application.UseCases.Incomes.Interfaces
{
    public interface IDeleteIncomeUseCase
    {
        Task DeleteIncome(Guid id, CancellationToken ctx);
    }
}
