using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
    public sealed class GreaterThanZeroAttribute : ValidationAttribute
    {
        public GreaterThanZeroAttribute()
            : base("O valor deve ser maior do que zero.")
        {
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return new ValidationResult(ErrorMessage ?? "Valor obrigatório.");
            }

            try
            {
                decimal parsed = Convert.ToDecimal(value);

                if (parsed <= 0)
                {
                    return new ValidationResult(ErrorMessage ?? "O valor deve ser maior do que zero.");
                }
            }
            catch
            {
                return new ValidationResult("Tipo numérico inválido.");
            }

            return ValidationResult.Success;
        }
    }
}
