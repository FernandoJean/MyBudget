using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed record CreateSubCategoryRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public Guid CategoryId { get; set; }
    }
}