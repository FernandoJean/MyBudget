namespace MyBudget.Core.Dtos.Category
{
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateCategoryRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
