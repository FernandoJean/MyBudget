using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Domain.Exceptions.SubCategory
{
    /// <summary>
    /// A subcategoria {0} não foi encontrada na base de dados.
    /// </summary>
    public sealed class SubcategoryIdNotFoundException : ValidationException
    {
        /// <summary>
        /// A subcategoria com o ID {0} não foi encontrada na base de dados.
        /// </summary>
        /// <param name="category"</param>
        public SubcategoryIdNotFoundException(Guid id) : base(string.Format(Resources.Exceptions.SubCategoryResources.SubcategoryIdNotFoundException, id))
        {
            Id = id;
        }

        [JsonPropertyName("id")]
        public Guid Id { get; }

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
