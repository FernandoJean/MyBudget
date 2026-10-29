namespace MyBudget.Domain.Dtos.Income
{
    public sealed record IncomeResponseDto
    {
        public Guid Id { get; init; }
        public DateTime TransactionDate { get; init; }
        public decimal Amount { get; init; }
        public string Description { get; init; } = string.Empty;
    }
}