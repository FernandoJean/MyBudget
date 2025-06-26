namespace MyBudget.Core.Dtos.Expense
{
    using MyBudget.Core.Enums;
    using System.ComponentModel.DataAnnotations;

    public sealed class UpdateStatusDto
    {
        [Required]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    }
}
