using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.Exceptions.File
{
    /// <summary>
    /// A extensão do arquivo não é permitida ou não foi informada.
    /// </summary>
    public sealed class InvalidFileExtensionException(string? extension) : ValidationException(string.Format(Resources.Exceptions.FileResources.InvalidFileExtensionException, extension ?? "desconhecida"))
    {
        public static string SerializeToJson(InvalidFileExtensionException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static InvalidFileExtensionException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<InvalidFileExtensionException>(json)
                ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}