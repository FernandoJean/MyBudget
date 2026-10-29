namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record CreateExpenseResponseDto
    {
        public Guid Id { get; init; }
    }
}