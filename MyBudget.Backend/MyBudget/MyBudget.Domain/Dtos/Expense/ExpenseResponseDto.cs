namespace MyBudget.Domain.Dtos
{
    using MyBudget.Domain.Enums;

    public sealed class ExpenseResponseDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public Guid SubCategoryId { get; set; }
        public string SubCategoryName { get; set; } = string.Empty;
        public string? Observation { get; set; }
    }
}