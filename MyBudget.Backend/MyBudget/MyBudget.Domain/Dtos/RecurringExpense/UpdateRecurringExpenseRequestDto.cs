using MyBudget.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.RecurringExpense
{
    public sealed record UpdateRecurringExpenseRequestDto
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
        public string Title { get; init; } = string.Empty;

        [Required(ErrorMessage = "O tipo de valor é obrigatório.")]
        public AmountType AmountType { get; init; }

        [Required(ErrorMessage = "O valor base é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor base deve ser maior que zero.")]
        public decimal BaseAmount { get; init; }

        [Required(ErrorMessage = "O dia de vencimento é obrigatório.")]
        [Range(1, 31, ErrorMessage = "O dia de vencimento deve estar entre 1 e 31.")]
        public int DueDay { get; init; }

        [Required(ErrorMessage = "A subcategoria é obrigatória.")]
        public Guid SubCategoryId { get; init; }

        public bool IsActive { get; init; } = true;

        [StringLength(500, ErrorMessage = "A observação deve ter no máximo 500 caracteres.")]
        public string? Observation { get; init; }
    }
}