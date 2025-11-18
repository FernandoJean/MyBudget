namespace MyBudget.Domain.Dtos.Charts
{
    public record ExpensesByCategoryResponseDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public IEnumerable<CategoryExpenseDto> Categories { get; set; } = [];
    }
}