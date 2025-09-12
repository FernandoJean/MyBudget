using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Category
{
    public sealed record CreateCategoryRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}