namespace MyBudget.Core.Dtos.Income
{
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateIncomeRequestDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public double Amount { get; set; }
    }
}
