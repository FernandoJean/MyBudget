using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed record UpdateSubcategoryDto
    {
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; init; } = string.Empty;

        public Guid CategoryId { get; init; }
    }
}