using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Users.Exceptions
{
    /// <summary>
    /// A senha atual informada está incorreta.
    /// </summary>
    public sealed class InvalidCurrentPasswordException() : ValidationException(string.Format(Resources.Exceptions.UserResources.InvalidCurrentPasswordException))
    {
        public static string SerializeToJson(InvalidCurrentPasswordException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static InvalidCurrentPasswordException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<InvalidCurrentPasswordException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}