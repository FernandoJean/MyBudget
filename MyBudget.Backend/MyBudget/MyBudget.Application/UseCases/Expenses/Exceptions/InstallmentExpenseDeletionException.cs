using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.UseCases.Expenses.Exceptions
{
    /// <summary>
    /// Esta despesa é uma prestação. Para removê-la, exclua a compra parcelada.
    /// </summary>
    public sealed class InstallmentExpenseDeletionException() : ValidationException(Resources.Exceptions.ExpenseResources.InstallmentExpenseDeletionException)
    {
        public static string SerializeToJson(InstallmentExpenseDeletionException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static InstallmentExpenseDeletionException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<InstallmentExpenseDeletionException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}