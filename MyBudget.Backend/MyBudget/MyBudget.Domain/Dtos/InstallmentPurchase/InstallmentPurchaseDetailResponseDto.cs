namespace MyBudget.Domain.Dtos.InstallmentPurchase
{
    public sealed record InstallmentPurchaseDetailResponseDto
    {
        public required InstallmentPurchaseResponseDto Purchase { get; init; }
        public IEnumerable<InstallmentDto> Installments { get; init; } = [];
    }
}