using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyBudget.Application.UseCases.Users.Exceptions
{
    /// <summary>
    /// A senha atual informada está incorreta.
    /// </summary>
    public sealed class NewPasswordSameAsCurrentException() : ValidationException(string.Format(Resources.Exceptions.UserResources.NewPasswordSameAsCurrentException))
    {
        public static string SerializeToJson(NewPasswordSameAsCurrentException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static NewPasswordSameAsCurrentException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<NewPasswordSameAsCurrentException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}