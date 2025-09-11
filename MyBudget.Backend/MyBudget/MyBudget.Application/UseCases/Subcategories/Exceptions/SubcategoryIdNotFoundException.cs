using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Subcategories.Exceptions
{
    /// <summary>
    /// A subcategoria {0} não foi encontrada na base de dados.
    /// </summary>
    /// <param name="id"> Subcategory Id </param>
    public sealed class SubcategoryIdNotFoundException(Guid id) : ValidationException(string.Format(Resources.Exceptions.SubcategoryResources.SubcategoryIdNotFoundException, id))
    {
        [JsonPropertyName("id")]
        public Guid Id { get; } = id;

        public static string SerializeToJson(SubcategoryIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static SubcategoryIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<SubcategoryIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
