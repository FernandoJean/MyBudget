using MyBudget.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Expense
{
    public sealed record UpdateStatusRequestDto
    {
        [Required(ErrorMessage = "O status de pagamento é obrigatório.")]
        public PaymentStatus PaymentStatus { get; init; } = PaymentStatus.Unpaid;
    }
}