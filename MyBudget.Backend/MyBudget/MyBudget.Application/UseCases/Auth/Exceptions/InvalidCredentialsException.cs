using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.UseCases.Auth.Exceptions
{
    /// <summary>
    /// Credenciais inválidas. O email ou senha fornecidos não correspondem a um usuário registrado.
    /// </summary>
    public sealed class InvalidCredentialsException() : ValidationException(Resources.Exceptions.AuthResources.InvalidCredentialsException)
    {
        public static string SerializeToJson(InvalidCredentialsException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static InvalidCredentialsException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<InvalidCredentialsException>(json) ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}