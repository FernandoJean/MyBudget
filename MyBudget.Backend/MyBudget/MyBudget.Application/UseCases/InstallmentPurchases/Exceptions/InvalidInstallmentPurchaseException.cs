using System.ComponentModel.DataAnnotations;

namespace MyBudget.Application.UseCases.InstallmentPurchases.Exceptions
{
    /// <param name="message"> Exception message </param>
    public sealed class InvalidInstallmentPurchaseException(string message) : ValidationException(message)
    {
    }
}