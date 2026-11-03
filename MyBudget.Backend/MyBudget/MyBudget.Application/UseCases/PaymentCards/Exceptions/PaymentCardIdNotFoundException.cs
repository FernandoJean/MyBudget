using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.PaymentCards.Exceptions
{
    /// <summary>
    /// O cartão de pagamento {0} não foi encontrado na base de dados.
    /// </summary>
    /// <param name="id"> Payment Card Id </param>
    public sealed class PaymentCardIdNotFoundException(Guid id) : ValidationException(string.Format(Resources.Exceptions.PaymentCardResources.PaymentCardIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

        public static string SerializeToJson(PaymentCardIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static PaymentCardIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<PaymentCardIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}