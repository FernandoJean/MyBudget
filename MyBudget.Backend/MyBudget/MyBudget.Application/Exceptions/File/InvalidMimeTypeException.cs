using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.Exceptions.File
{
    /// <summary>
    /// O tipo MIME real (Magic Bytes) do arquivo é inválido ou incompatível.
    /// </summary>
    public sealed class InvalidMimeTypeException(string mimeType) : ValidationException(string.Format(Resources.Exceptions.FileResources.InvalidMimeTypeException, mimeType))
    {
        public static string SerializeToJson(InvalidMimeTypeException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static InvalidMimeTypeException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<InvalidMimeTypeException>(json)
                ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}