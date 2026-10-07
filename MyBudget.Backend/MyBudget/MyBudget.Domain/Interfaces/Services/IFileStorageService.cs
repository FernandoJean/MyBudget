namespace MyBudget.Domain.Interfaces.Services;

public interface IFileStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default);

    Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default);

    Task<(Stream stream, string contentType)> GetFileAsync(string fileKey, CancellationToken cancellationToken);
}