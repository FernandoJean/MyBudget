namespace MyBudget.Domain.Dtos.Subcategory
{
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateSubCategoryRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public Guid CategoryId { get; set; }
    }
}
