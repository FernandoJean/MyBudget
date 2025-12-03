namespace MyBudget.Domain.Dtos.Charts
{
    public record ExpensesBySubcategoryResponseDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public IEnumerable<SubcategoryExpenseDto> Subcategories { get; set; } = [];
    }
}
