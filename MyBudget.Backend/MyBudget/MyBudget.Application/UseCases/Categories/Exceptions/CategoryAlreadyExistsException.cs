namespace MyBudget.Application.UseCases.Categories.Exceptions
{
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    /// <summary>
    /// A categoria {0} já existe na base de dados.
    /// </summary>
    public sealed class CategoryAlreadyExistsException : ValidationException
    {
        /// <summary>
        /// A categoria {0} já existe na base de dados.
        /// </summary>
        /// <param name="name"> Extensão </param>
        public CategoryAlreadyExistsException(string name) : base(string.Format(Resources.Exceptions.CategoryResources.CategoryAlreadyExistsException, name))
        {
            Name = name;
        }

        [JsonPropertyName("name")]
        public string Name { get; }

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
