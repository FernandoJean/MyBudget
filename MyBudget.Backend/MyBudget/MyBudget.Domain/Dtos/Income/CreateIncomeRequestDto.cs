using MyBudget.Domain.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Income
{
    public sealed record CreateIncomeRequestDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [GreaterThanZero(ErrorMessage = "O valor da receita deve ser maior do que zero")]
        public decimal Amount { get; set; }
    }
}