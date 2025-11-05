using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.Income
{
    public sealed record UpdateIncomeRequestDto
    {
        public DateTime Date { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "O valor da receita deve ser maior do que zero")]
        public double Amount { get; set; }

        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;
    }
}