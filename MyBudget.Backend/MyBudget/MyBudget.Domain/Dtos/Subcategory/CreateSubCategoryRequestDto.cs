using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Subcategory
{
    public sealed record CreateSubCategoryRequestDto
    {
        [Required(ErrorMessage = "O nome da subcategoria é obrigatório.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "O nome da subcategoria deve ter entre 1 e 100 caracteres.")]
        public string Name { get; init; } = string.Empty;

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public Guid CategoryId { get; init; }
    }
}