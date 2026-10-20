using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.RecurringExpenses.Exceptions
{
    /// <summary>
    /// A conta fixa {0} não foi encontrada na base de dados.
    /// </summary>
    /// <param name="id"> Recurring Expense Id </param>
    public sealed class RecurringExpenseIdNotFoundException(Guid id)
        : ValidationException(string.Format(Resources.Exceptions.RecurringExpenseResources.RecurringExpenseIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

        public static string SerializeToJson(RecurringExpenseIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static RecurringExpenseIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<RecurringExpenseIdNotFoundException>(json)
                ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}