using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Categories.Exceptions
{
    /// <summary>
    /// A categoria {0} já existe na base de dados.
    /// </summary>
    /// <param name="name"> Category name </param>
    public sealed class CategoryAlreadyExistsException(string name) : ValidationException(string.Format(Resources.Exceptions.CategoryResources.CategoryAlreadyExistsException, name))
    {
        [JsonPropertyName("name")]
        public string Name { get; } = name;

        public static string SerializeToJson(CategoryAlreadyExistsException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static CategoryAlreadyExistsException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<CategoryAlreadyExistsException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
