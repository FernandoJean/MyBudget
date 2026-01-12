using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed record CreateSubCategoryRequestDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public Guid CategoryId { get; set; }
    }
}