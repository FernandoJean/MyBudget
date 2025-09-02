namespace MyBudget.Domain.Dtos.Expense
{
    using MyBudget.Domain.Enums;
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateExpenseRequestDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor da despesa deve ser maior do que zero.")]
        public double Amount { get; set; }

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        [Required]
        public Guid SubCategoryId { get; set; }

        public string? Observation { get; set; }
    }
}
