namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record DailyDataDto
    {
        public string TransactionDate { get; init; } = string.Empty;
        public decimal Salary { get; init; }
        public decimal Cost { get; init; }
        public decimal UnpaidCost { get; init; }
        public bool IsToday { get; init; }
    }
}