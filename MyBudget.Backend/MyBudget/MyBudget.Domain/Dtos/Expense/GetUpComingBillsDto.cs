using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record GetUpComingBillsDto
    {
        public Guid Id { get; init; }
        public decimal Amount { get; init; }
        public string Description { get; init; } = string.Empty;
        public PaymentMethod PaymentMethod { get; init; }
        public Guid? PaymentCardId { get; init; }
        public DateTime? DueDate { get; init; }
    }
}