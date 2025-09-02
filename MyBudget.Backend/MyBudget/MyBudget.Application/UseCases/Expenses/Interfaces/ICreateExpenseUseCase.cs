using MyBudget.Domain.Dtos.Expense;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface ICreateExpenseUseCase
    {
        Task<CreateExpenseResponseDto> CreateExpense(CreateExpenseRequestDto createExpenseDto, CancellationToken ctx);
    }
}
