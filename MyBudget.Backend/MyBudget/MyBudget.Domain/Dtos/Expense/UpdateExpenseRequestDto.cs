using MyBudget.Domain.Enums;
using MyBudget.Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record UpdateExpenseRequestDto
    {
        public DateTime TransactionDate { get; set; }

        [GreaterThanZero(ErrorMessage = "O valor da despesa deve ser maior do que zero.")]
        public decimal Amount { get; set; }

        [StringLength(255, MinimumLength = 1)]
        public string Description { get; set; } = string.Empty;

        public Guid SubCategoryId { get; set; } = Guid.NewGuid();
        public PaymentStatus PaymentStatus { get; set; }
        public string? Observation { get; set; }
        public DateTime? DueDate { get; set; }
    }
}