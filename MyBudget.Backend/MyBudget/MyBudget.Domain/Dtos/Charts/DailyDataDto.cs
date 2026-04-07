namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record DailyDataDto
    {
        public string TransactionDate { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public decimal Cost { get; set; }
        public decimal UnpaidCost { get; set; }
        public bool IsToday { get; set; }
    }
}