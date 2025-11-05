using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.CashFlows.Exceptions
{
    /// <summary>
    /// O fluxo de caixa {0} não foi encontrado na base de dados.
    /// </summary>
    /// <param name="id"> Category Id </param>
    public sealed class CashFlowIdNotFoundException(Guid id) : ValidationException(string.Format(Resources.Exceptions.CashFlowResources.CashFlowIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

        public static string SerializeToJson(CashFlowIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static CashFlowIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<CashFlowIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
