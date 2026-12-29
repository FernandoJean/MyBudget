using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.InstallmentPurchase
{
    public sealed record UpdateInstallmentPurchaseRequestDto
    {
        [Required(ErrorMessage = "O nome da conta é obrigatório.")]
        [StringLength(240, MinimumLength = 1, ErrorMessage = "O nome deve ter entre 1 e 240 caracteres.")]
        public string Title { get; init; } = string.Empty;

        [Required(ErrorMessage = "A subcategoria é obrigatória.")]
        public Guid SubCategoryId { get; init; }

        [StringLength(500, ErrorMessage = "A observação deve ter no máximo 500 caracteres.")]
        public string? Observation { get; init; }
    }
}