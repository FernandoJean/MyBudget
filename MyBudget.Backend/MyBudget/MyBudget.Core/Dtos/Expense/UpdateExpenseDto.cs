namespace MyBudget.Core.Dtos.Expense
{
    using MyBudget.Core.Enums;

    public sealed class UpdateExpenseDto
    {
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string SubCategoryId { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public string? Observation { get; set; }
    }
}
