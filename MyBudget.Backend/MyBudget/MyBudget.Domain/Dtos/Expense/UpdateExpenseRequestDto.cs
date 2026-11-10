using MyBudget.Domain.Enums;
using MyBudget.Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record UpdateExpenseRequestDto
    {
        [Required(ErrorMessage = "A data da transação é obrigatória.")]
        public DateTime TransactionDate { get; init; }

        [Required(ErrorMessage = "O valor da despesa é obrigatório.")]
        [GreaterThanZero(ErrorMessage = "O valor da despesa deve ser maior do que zero.")]
        public decimal Amount { get; init; }

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "A descrição deve ter entre 1 e 255 caracteres.")]
        public string Description { get; init; } = string.Empty;

        [Required(ErrorMessage = "A subcategoria é obrigatória.")]
        public Guid SubCategoryId { get; init; }

        [Required(ErrorMessage = "O status de pagamento é obrigatório.")]
        public PaymentStatus PaymentStatus { get; init; }

        [Required(ErrorMessage = "O método de pagamento é obrigatório.")]
        public PaymentMethod PaymentMethod { get; init; }

        public Guid? PaymentCardId { get; init; }

        public string? Observation { get; init; }

        [NotPastDate(ErrorMessage = "A data de vencimento não pode ser anterior a hoje.")]
        public DateTime? DueDate { get; init; }
    }
}