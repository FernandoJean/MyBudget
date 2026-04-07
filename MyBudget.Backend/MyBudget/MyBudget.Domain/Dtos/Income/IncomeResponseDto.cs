namespace MyBudget.Domain.Dtos.Income
{
    public sealed record IncomeResponseDto
    {
        public Guid Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}