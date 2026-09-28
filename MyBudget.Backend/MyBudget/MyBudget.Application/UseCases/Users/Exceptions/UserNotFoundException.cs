using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Users.Exceptions
{
    /// <summary>
    /// O usuário com id {0} não foi encontrado na base de dados.
    /// </summary>
    /// <param name="userId"> User id </param>
    public sealed class UserNotFoundException(Guid userId) : KeyNotFoundException(string.Format(Resources.Exceptions.UserResources.UserNotFoundException, userId))
    {
        [JsonPropertyName("userId")]
        public Guid UserId { get; } = userId;

        public static string SerializeToJson(UserNotFoundException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static UserNotFoundException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<UserNotFoundException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}