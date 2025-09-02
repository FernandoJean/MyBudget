namespace MyBudget.Domain.Dtos.Expense
{
    using MyBudget.Domain.Enums;
    using System.ComponentModel.DataAnnotations;

    public sealed class UpdateStatusDto
    {
        [Required]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    }
}
