namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record CategoryExpenseDto
    {
        public string CategoryName { get; init; } = string.Empty;
        public decimal Total { get; init; }
    }
}