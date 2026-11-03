using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.PaymentCard
{
    public sealed record UpdatePaymentCardRequestDto
    {
        [Required(ErrorMessage = "O nome do cartão é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome do cartão deve ter entre 2 e 100 caracteres.")]
        public string Name { get; init; } = string.Empty;

        [Required(ErrorMessage = "A cor do cartão é obrigatória.")]
        [RegularExpression("^#([A-Fa-f0-9]{6})$", ErrorMessage = "A cor deve ser um código hexadecimal válido (ex: #8A05BE).")]
        public string Color { get; init; } = string.Empty;

        public bool IsActive { get; init; } = true;
    }
}