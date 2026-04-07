namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed record CategoryWithSubcategoriesDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public IEnumerable<SubcategoryListItemDto> Subcategories { get; init; } = Array.Empty<SubcategoryListItemDto>();
    }
}