namespace MyBudget.Domain.Dtos.Income
{
    public sealed class UpdateIncomeDto
    {
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
