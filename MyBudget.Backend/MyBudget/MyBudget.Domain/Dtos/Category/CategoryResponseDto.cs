namespace MyBudget.Domain.Dtos.Category
{
    public sealed record CategoryResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SubCategoryCount { get; set; }
    }
}