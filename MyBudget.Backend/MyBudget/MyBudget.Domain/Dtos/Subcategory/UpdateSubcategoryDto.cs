using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed class UpdateSubcategoryDto
    {
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
    }
}
