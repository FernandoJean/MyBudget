using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos.InstallmentPurchase
{
    public sealed record InstallmentDto
    {
        public Guid ExpenseId { get; init; }
        public int Number { get; init; }
        public decimal Amount { get; init; }
        public DateTime? DueDate { get; init; }
        public PaymentStatus PaymentStatus { get; init; }
    }
}