namespace MyBudget.Domain.Dtos.Income
{
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateIncomeRequestDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        public double Amount { get; set; }
    }
}
