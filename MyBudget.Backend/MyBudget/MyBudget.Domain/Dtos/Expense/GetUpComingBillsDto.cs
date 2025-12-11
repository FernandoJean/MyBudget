namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record GetUpComingBillsDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
    }
}