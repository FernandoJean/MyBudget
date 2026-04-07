using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Users.Exceptions
{
    /// <summary>
    /// O usuário {0} já existe na base de dados.
    /// </summary>
    /// <param name="name"> User name </param>
    public sealed class UserAlreadyExistsException(string name) : ValidationException(string.Format(Resources.Exceptions.UserResources.UserAlreadyExistsException, name))
    {
        [JsonPropertyName("name")]
        public string Name { get; } = name;

        public static string SerializeToJson(UserAlreadyExistsException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static UserAlreadyExistsException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<UserAlreadyExistsException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}