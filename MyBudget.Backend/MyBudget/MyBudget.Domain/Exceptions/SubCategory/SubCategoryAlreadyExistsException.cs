namespace MyBudget.Domain.Exceptions.SubCategory
{
    using System.Text.Json.Serialization;
    using System.Text.Json;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// A subcategoria {0} já existe na base de dados.
    /// </summary>
    public sealed class SubCategoryAlreadyExistsException : ValidationException
    {
        /// <summary>
        /// A subcategoria {0} já existe na base de dados.
        /// </summary>
        /// <param name="name"> Extensão </param>
        public SubCategoryAlreadyExistsException(string name) : base(string.Format(Resources.Exceptions.SubCategoryResources.SubCategoryAlreadyExistsException, name))
        {
            Name = name;
        }

        [JsonPropertyName("name")]
        public string Name { get; }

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
