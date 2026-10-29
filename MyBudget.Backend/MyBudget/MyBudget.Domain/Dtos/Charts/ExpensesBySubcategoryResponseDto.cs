namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record ExpensesBySubcategoryResponseDto
    {
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public IEnumerable<SubcategoryExpenseDto> Subcategories { get; init; } = [];
    }
}