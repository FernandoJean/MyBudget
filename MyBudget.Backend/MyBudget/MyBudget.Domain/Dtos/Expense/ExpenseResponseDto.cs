using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record ExpenseResponseDto
    {
        public Guid Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public Guid SubcategoryId { get; set; }
        public string SubcategoryName { get; set; } = string.Empty;
        public string? Observation { get; set; }
        public DateTime? DueDate { get; set; }
    }
}