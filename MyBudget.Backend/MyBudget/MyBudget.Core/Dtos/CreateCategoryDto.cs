namespace MyBudget.Core.Dtos
{
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateCategoryDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
