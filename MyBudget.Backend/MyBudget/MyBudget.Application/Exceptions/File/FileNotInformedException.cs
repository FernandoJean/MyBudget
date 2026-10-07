using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace MyBudget.Application.Exceptions.File
{
    /// <summary>
    /// Nenhum arquivo foi informado ou o arquivo enviado está vazio.
    /// </summary>
    public sealed class FileNotInformedException()
        : ValidationException(string.Format(Resources.Exceptions.FileResources.FileNotInformedException))
    {
        public static string SerializeToJson(FileNotInformedException exception)
        {
            return JsonSerializer.Serialize(exception);
        }

        public static FileNotInformedException DeserializeFromJson(string json)
        {
            return JsonSerializer.Deserialize<FileNotInformedException>(json)
                ?? throw new InvalidOperationException("Falha na desserialização da exceção.");
        }
    }
}