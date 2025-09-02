namespace MyBudget.Domain.Exceptions.Category
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    using System.Text.Json;
    using MyBudget.Domain.Resources.Exceptions;

    /// <summary>
    /// A categoria {0} não foi encontrada na base de dados.
    /// </summary>
    public sealed class CategoryIdNotFoundException : ValidationException
    {
        /// <summary>
        /// A categoria com o ID {0} não foi encontrada na base de dados.
        /// </summary>
        /// <param name="category"</param>
        public CategoryIdNotFoundException(Guid id) : base(string.Format(Resources.Exceptions.CategoryResources.CategoryIdNotFoundException, id))
        {
            Id = id;
        }

        [JsonPropertyName("id")]
        public Guid Id { get; }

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
