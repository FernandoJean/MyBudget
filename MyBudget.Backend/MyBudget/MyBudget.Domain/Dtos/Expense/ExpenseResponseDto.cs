using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record ExpenseResponseDto
    {
        public Guid Id { get; init; }
        public DateTime TransactionDate { get; init; }
        public decimal Amount { get; init; }
        public string Description { get; init; } = string.Empty;
        public PaymentStatus PaymentStatus { get; init; }
        public PaymentMethod PaymentMethod { get; init; }
        public Guid? PaymentCardId { get; init; }
        public Guid SubcategoryId { get; init; }
        public string SubcategoryName { get; init; } = string.Empty;
        public string? Observation { get; init; }
        public DateTime? DueDate { get; init; }
        public Guid? InstallmentPurchaseId { get; init; }
        public int? InstallmentNumber { get; init; }
    }
}