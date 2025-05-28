namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;

    public interface IExpenseUseCase
    {
        Task<Expense> Post(CreateExpenseDto createExpenseDto, CancellationToken ctx);
        Task<IEnumerable<ExpenseDto>> GetAll(ExpenseFilterDto expenseFilterDto, CancellationToken ctx);
    }
}