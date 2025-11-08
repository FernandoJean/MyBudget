namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record DailyDataDto
    {
        public string Date { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public decimal Cost { get; set; }
        public decimal UnpaidCost { get; set; }
        public bool IsToday { get; set; }
    }
}
