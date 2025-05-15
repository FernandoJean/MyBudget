namespace MyBudget.Core.Dtos
{
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateSubCategoryDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public Guid CategoryId { get; set; }
    }
}
