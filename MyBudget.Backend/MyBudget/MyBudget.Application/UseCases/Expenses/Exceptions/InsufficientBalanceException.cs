using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.UseCases.Expenses.Exceptions
{
    /// <summary>
    /// Não há saldo suficiente para pagar esta despesa
    /// </summary>
    public sealed class InsufficientBalanceException() : ValidationException(Resources.Exceptions.ExpenseResources.InsufficientBalanceException)
    {
        public static string SerializeToJson(ExpenseIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static ExpenseIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<ExpenseIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
