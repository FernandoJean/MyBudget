using MyBudget.Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Income
{
    public sealed record UpdateIncomeRequestDto
    {
        public DateTime TransactionDate { get; set; }

        [GreaterThanZero(ErrorMessage = "O valor da receita deve ser maior do que zero")]
        public decimal Amount { get; set; }

        [StringLength(255, MinimumLength = 1)]
        public string Description { get; set; } = string.Empty;
    }
}