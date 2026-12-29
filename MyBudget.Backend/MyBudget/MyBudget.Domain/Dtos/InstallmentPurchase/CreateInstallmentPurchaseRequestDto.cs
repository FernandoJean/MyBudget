using MyBudget.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.InstallmentPurchase
{
    public sealed record CreateInstallmentPurchaseRequestDto
    {
        [Required(ErrorMessage = "O nome da conta é obrigatório.")]
        [StringLength(240, MinimumLength = 1, ErrorMessage = "O nome deve ter entre 1 e 240 caracteres.")]
        public string Title { get; init; } = string.Empty;

        [Required(ErrorMessage = "A subcategoria é obrigatória.")]
        public Guid SubCategoryId { get; init; }

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        public PaymentMethod PaymentMethod { get; init; }

        public Guid? PaymentCardId { get; init; }

        [Range(0.01, 99999999.99, ErrorMessage = "O valor total deve ser maior que zero.")]
        public decimal TotalAmount { get; init; }

        [Range(0.01, 99999999.99, ErrorMessage = "O valor da prestação deve ser maior que zero.")]
        public decimal? InstallmentAmount { get; init; }

        [Range(2, 600, ErrorMessage = "A quantidade de prestações deve estar entre 2 e 600.")]
        public int InstallmentCount { get; init; }

        [Range(1, 600, ErrorMessage = "A prestação atual é inválida.")]
        public int InitialInstallment { get; init; } = 1;

        [Required(ErrorMessage = "O vencimento da 1ª prestação é obrigatório.")]
        public DateTime? FirstDueDate { get; init; }

        [StringLength(500, ErrorMessage = "A observação deve ter no máximo 500 caracteres.")]
        public string? Observation { get; init; }
    }
}