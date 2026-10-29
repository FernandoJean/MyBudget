namespace MyBudget.Domain.Dtos.RecurringExpense
{
    public sealed record CreateRecurringExpenseResponseDto
    {
        public Guid Id { get; init; }
    }
}