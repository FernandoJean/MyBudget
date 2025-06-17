namespace MyBudget.Core.Exceptions.Expense
{
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    /// <summary>
    /// A despesa {0} não foi encontrada na base de dados.
    /// </summary>
    public sealed class ExpenseIdNotFoundException : ValidationException
    {
        /// <summary>
        /// A despesa com o ID {0} não foi encontrada na base de dados.
        /// </summary>
        /// <param name="extension"</param>
        public ExpenseIdNotFoundException(Guid id) : base(string.Format(Resources.Exceptions.ExpenseResources.ExpenseIdNotFoundException, id))
        {
            Id = id;
        }

        [JsonPropertyName("id")]
        public Guid Id { get; }

        public static string SerializeToJson(ExpenseIdNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static ExpenseIdNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<ExpenseIdNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}
