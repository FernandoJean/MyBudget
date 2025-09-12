namespace MyBudget.Domain.Dtos.Income
{
    public sealed record IncomeResponseDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}