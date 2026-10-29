namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record SubcategoryExpenseDto
    {
        public string SubcategoryName { get; init; } = string.Empty;
        public decimal Total { get; init; }
    }
}