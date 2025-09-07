using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Subcategories.Exceptions
{
    /// <summary>
    /// A subcategoria {0} já existe na base de dados.
    /// </summary>
    /// <param name="name"> Extensão </param>
    public sealed class SubCategoryAlreadyExistsException(string name) : ValidationException(string.Format(Resources.Exceptions.SubCategoryResources.SubCategoryAlreadyExistsException, name))
    {
        [JsonPropertyName("name")]
        public string Name { get; } = name;

        public static string SerializeToJson(SubCategoryAlreadyExistsException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static SubCategoryAlreadyExistsException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<SubCategoryAlreadyExistsException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
