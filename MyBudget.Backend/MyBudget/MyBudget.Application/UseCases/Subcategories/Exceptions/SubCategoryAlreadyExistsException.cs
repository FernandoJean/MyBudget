using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Subcategories.Exceptions
{
    /// <summary>
    /// A subcategoria {0} já existe na base de dados.
    /// </summary>
    /// <param name="name"> Subcategory Name </param>
    public sealed class SubcategoryAlreadyExistsException(string name) : ValidationException(string.Format(Resources.Exceptions.SubcategoryResources.SubcategoryAlreadyExistsException, name))
    {
        [JsonPropertyName("name")]
        public string Name { get; } = name;

        public static string SerializeToJson(SubcategoryAlreadyExistsException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static SubcategoryAlreadyExistsException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<SubcategoryAlreadyExistsException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
