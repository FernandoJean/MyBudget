using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
    public sealed class NotPastDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true;
            }

            if (value is DateTime date)
            {
                return date.Date >= DateTime.UtcNow.Date;
            }

            return false;
        }
    }
}