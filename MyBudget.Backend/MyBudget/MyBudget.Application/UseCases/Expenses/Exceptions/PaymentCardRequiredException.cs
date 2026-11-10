using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.UseCases.Expenses.Exceptions
{
    /// <summary>
    /// Selecione qual cartão foi utilizado na compra.
    /// </summary>
    public sealed class PaymentCardRequiredException() : ValidationException(Resources.Exceptions.ExpenseResources.PaymentCardRequiredException)
    {
        public static string SerializeToJson(PaymentCardRequiredException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static PaymentCardRequiredException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<PaymentCardRequiredException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}