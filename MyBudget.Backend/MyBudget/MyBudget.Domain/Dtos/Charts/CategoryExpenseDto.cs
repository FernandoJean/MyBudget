namespace MyBudget.Domain.Dtos.Charts
{
    public record CategoryExpenseDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}