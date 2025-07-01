namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Dtos.Expense;

    public interface IExpenseUseCase
    {
        Task<CreateExpenseResponseDto> Post(CreateExpenseRequestDto createExpenseDto, CancellationToken ctx);
        Task<IEnumerable<ExpenseResponseDto>> GetAll(ExpenseFilterDto expenseFilterDto, CancellationToken ctx);
        Task Delete(Guid id, CancellationToken ctx);
        Task Patch(Guid id, UpdateStatusDto updateStatusDto, CancellationToken ctx);
        Task Put(Guid id, UpdateExpenseDto updateExpenseDto, CancellationToken ctx);
    }
}