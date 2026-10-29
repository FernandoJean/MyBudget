namespace MyBudget.Domain.Dtos.RecurringExpense
{
    using MyBudget.Domain.Enums;
    using System.ComponentModel.DataAnnotations;

    public sealed record CreateRecurringExpenseRequestDto
    {
        [Required(ErrorMessage = "A subcategoria é obrigatória.")]
        public Guid SubCategoryId { get; init; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "O título deve ter entre 1 e 255 caracteres.")]
        public string Title { get; init; } = string.Empty;

        [Required(ErrorMessage = "O tipo do valor é obrigatório.")]
        public AmountType AmountType { get; init; }

        [Required(ErrorMessage = "O valor base é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor base deve ser maior que zero.")]
        public decimal BaseAmount { get; init; }

        [Required(ErrorMessage = "O dia de vencimento é obrigatório.")]
        [Range(1, 31, ErrorMessage = "O dia de vencimento deve estar entre 1 e 31.")]
        public int DueDay { get; init; }

        [StringLength(500, ErrorMessage = "A observação deve ter no máximo 500 caracteres.")]
        public string? Observation { get; init; }
    }
}