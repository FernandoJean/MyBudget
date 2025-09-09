using MyBudget.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed class UpdateStatusRequestDto
    {
        [Required]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    }
}
