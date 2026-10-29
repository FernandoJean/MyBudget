namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record ExpensesByCategoryResponseDto
    {
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public IEnumerable<CategoryExpenseDto> Categories { get; init; } = [];
    }
}