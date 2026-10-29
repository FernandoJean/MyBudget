namespace MyBudget.Domain.Dtos.Category
{
    public sealed record CategoryResponseDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public int SubCategoryCount { get; init; }
    }
}