using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Category
{
    public sealed record UpdateCategoryRequestDto
    {
        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "O nome da categoria deve ter entre 1 e 100 caracteres.")]
        public string Name { get; init; } = string.Empty;
    }
}