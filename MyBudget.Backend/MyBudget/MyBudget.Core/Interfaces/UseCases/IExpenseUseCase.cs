namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;

    public interface IExpenseUseCase
    {
        Task<CreateExpenseResponseDto> Post(CreateExpenseDto createExpenseDto, CancellationToken ctx);
        Task<IEnumerable<ExpenseDto>> GetAll(ExpenseFilterDto expenseFilterDto, CancellationToken ctx);
    }
}