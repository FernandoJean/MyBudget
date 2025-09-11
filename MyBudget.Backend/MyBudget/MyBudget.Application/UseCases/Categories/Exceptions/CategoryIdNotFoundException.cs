using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Categories.Exceptions
{
    /// <summary>
    /// A categoria {0} não foi encontrada na base de dados.
    /// </summary>
    /// <param name="id"> Category Id </param>
    public sealed class CategoryIdNotFoundException(Guid id) : ValidationException(string.Format(Resources.Exceptions.CategoryResources.CategoryIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

        public static string SerializeToJson(CategoryIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static CategoryIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<CategoryIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
