namespace MyBudget.Domain.Exceptions.Income
{
    using System;
    using System.Text.Json.Serialization;
    using System.Text.Json;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// A receita {0} não foi encontrada na base de dados.
    /// </summary>
    public sealed class IncomeIdNotFoundException : ValidationException
    {
        /// <summary>
        /// A receita com o ID {0} não foi encontrada na base de dados.
        /// </summary>
        /// <param name="income"</param>
        public IncomeIdNotFoundException(Guid id) : base(string.Format(Resources.Exceptions.IncomeResources.IncomeIdNotFoundException, id))
        {
            Id = id;
        }

        [JsonPropertyName("id")]
        public Guid Id { get; }

        public static string SerializeToJson(IncomeIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static IncomeIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<IncomeIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
