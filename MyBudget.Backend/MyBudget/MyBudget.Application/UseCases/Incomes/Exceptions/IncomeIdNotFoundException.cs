using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Incomes.Exceptions
{
    /// <summary>
    /// A receita {0} não foi encontrada na base de dados.
    /// </summary>
    /// <param name="id"> Income Id </param>
    public sealed class IncomeIdNotFoundException(Guid id) : ValidationException(string.Format(Resources.Exceptions.IncomeResources.IncomeIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

        public static string SerializeToJson(IncomeIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static IncomeIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<IncomeIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
