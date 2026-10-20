using MyBudget.Domain.Dtos.RecurringExpense;

namespace MyBudget.Application.UseCases.RecurringExpenses.Interfaces
{
    public interface IUpdateRecurringExpenseUseCase
    {
        Task UpdateAsync(Guid id, UpdateRecurringExpenseRequestDto updateDto, CancellationToken ctx);
    }
}