using MyBudget.Application.Resources.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.InstallmentPurchases.Exceptions
{
    /// <summary>
    /// A compra parcelada {0} não foi encontrada na base de dados.
    /// </summary>
    /// <param name="id"> Id da compra parcelada </param>
    public sealed class InstallmentPurchaseIdNotFoundException(Guid id) : ValidationException(string.Format(InstallmentPurchaseResources.InstallmentPurchaseIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

        public static string SerializeToJson(InstallmentPurchaseIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static InstallmentPurchaseIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<InstallmentPurchaseIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}