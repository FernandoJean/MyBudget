using MyBudget.Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Income
{
    public sealed record UpdateIncomeRequestDto
    {
        [Required(ErrorMessage = "A data da transação é obrigatória.")]
        public DateTime TransactionDate { get; init; }

        [Required(ErrorMessage = "O valor da receita é obrigatório.")]
        [GreaterThanZero(ErrorMessage = "O valor da receita deve ser maior do que zero.")]
        public decimal Amount { get; init; }

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "A descrição deve ter entre 1 e 255 caracteres.")]
        public string Description { get; init; } = string.Empty;
    }
}