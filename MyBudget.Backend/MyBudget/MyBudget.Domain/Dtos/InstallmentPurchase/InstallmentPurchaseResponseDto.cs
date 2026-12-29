using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos.InstallmentPurchase
{
    public record InstallmentPurchaseResponseDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public Guid SubCategoryId { get; init; }
        public Guid? PaymentCardId { get; init; }
        public PaymentMethod PaymentMethod { get; init; }
        public decimal TotalAmount { get; init; }
        public decimal InstallmentAmount { get; init; }
        public int InstallmentCount { get; init; }
        public int InitialInstallment { get; init; }
        public DateTime FirstDueDate { get; init; }
        public string? Observation { get; init; }
        public int? CurrentInstallment { get; init; }
        public DateTime? NextDueDate { get; init; }
        public int RemainingInstallments { get; init; }
        public decimal RemainingAmount { get; init; }
    }
}