using MyBudget.Domain.Enums;
using MyBudget.Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record CreateExpenseRequestDto
    {
        [Required(ErrorMessage = "A data da transação é obrigatória.")]
        public DateTime TransactionDate { get; set; }

        [Required(ErrorMessage = "O valor da despesa é obrigatório.")]
        [GreaterThanZero(ErrorMessage = "O valor da despesa deve ser maior do que zero.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "A descrição deve ter entre 1 e 255 caracteres.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "O status de pagamento é obrigatório.")]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        [Required(ErrorMessage = "O método de pagamento é obrigatório.")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Pix;

        [Required(ErrorMessage = "A subcategoria é obrigatória.")]
        public Guid SubCategoryId { get; set; }

        public string? Observation { get; set; }

        [NotPastDate(ErrorMessage = "A data de vencimento não pode ser anterior a hoje.")]
        public DateTime? DueDate { get; set; }
    }
}