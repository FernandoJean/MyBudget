using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record GetUpComingBillsDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
        public DateTime? DueDate { get; set; }
    }
}