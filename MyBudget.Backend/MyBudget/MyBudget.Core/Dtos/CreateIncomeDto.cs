namespace MyBudget.Core.Dtos
{
    using System.ComponentModel.DataAnnotations;

    public sealed class CreateIncomeDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public double Amount { get; set; }
    }
}
