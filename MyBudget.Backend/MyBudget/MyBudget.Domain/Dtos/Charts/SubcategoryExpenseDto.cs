namespace MyBudget.Domain.Dtos.Charts
{
    public record SubcategoryExpenseDto
    {
        public string SubcategoryName { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}
