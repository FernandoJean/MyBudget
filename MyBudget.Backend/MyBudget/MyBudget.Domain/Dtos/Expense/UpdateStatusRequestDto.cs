using MyBudget.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record UpdateStatusRequestDto
    {
        [Required]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    }
}