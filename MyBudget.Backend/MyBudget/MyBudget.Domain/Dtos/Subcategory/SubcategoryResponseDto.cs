namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed record SubcategoryResponseDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public Guid CategoryId { get; init; }
        public string CategoryName { get; init; } = string.Empty;
    }
}