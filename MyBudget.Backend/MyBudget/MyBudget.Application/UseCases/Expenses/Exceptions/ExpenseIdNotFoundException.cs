using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Expenses.Exceptions
{
    /// <summary>
    /// A despesa {0} não foi encontrada na base de dados.
    /// </summary>
    /// <remarks>
    /// A despesa com o ID {0} não foi encontrada na base de dados.
    /// </remarks>
    /// <param name="extension"</param>
    public sealed class ExpenseIdNotFoundException(Guid id) : ValidationException(string.Format(Resources.Exceptions.ExpenseResources.ExpenseIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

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
