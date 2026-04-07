using MyBudget.Domain.Enums;
using MyBudget.Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record CreateExpenseRequestDto
    {
        [Required]
        public DateTime TransactionDate { get; set; }

        [Required]
        [GreaterThanZero(ErrorMessage = "O valor da despesa deve ser maior do que zero.")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 1)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        [Required]
        public Guid SubCategoryId { get; set; }

        public string? Observation { get; set; }

        [NotPastDate(ErrorMessage = "A data de vencimento não pode ser anterior a hoje.")]
        public DateTime? DueDate { get; set; }
    }
}