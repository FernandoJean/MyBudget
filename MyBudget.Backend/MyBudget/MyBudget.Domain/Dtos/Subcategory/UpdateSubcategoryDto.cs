namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed class UpdateSubcategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
    }
}
