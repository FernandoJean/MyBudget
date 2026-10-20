namespace MyBudget.Application.UseCases.RecurringExpenses.Interfaces
{
    using MyBudget.Domain.Dtos.RecurringExpense;

    public interface ICreateRecurringExpenseUseCase
    {
        Task<CreateRecurringExpenseResponseDto> CreateRecurringExpense(CreateRecurringExpenseRequestDto requestDto, CancellationToken ctx);
    }
}