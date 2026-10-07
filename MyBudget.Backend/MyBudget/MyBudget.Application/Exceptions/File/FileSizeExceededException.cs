using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.Exceptions.File
{
    /// <summary>
    /// O tamanho do arquivo excede o limite máximo permitido.
    /// </summary>
    public sealed class FileSizeExceededException(long maxMb) : ValidationException(string.Format(Resources.Exceptions.FileResources.FileSizeExceededException, maxMb))
    {
        public static string SerializeToJson(FileSizeExceededException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static FileSizeExceededException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<FileSizeExceededException>(json)
                ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}