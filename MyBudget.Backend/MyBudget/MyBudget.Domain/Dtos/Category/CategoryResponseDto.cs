namespace MyBudget.Domain.Dtos.Category
{
    public sealed class CategoryResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
