using HeyRed.Mime;
using Microsoft.AspNetCore.Hosting;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Infrastructure.Storage;

public class LocalStorageService(IWebHostEnvironment environment) : IFileStorageService
{
    private readonly IWebHostEnvironment _environment = environment;
    private const string UploadsFolder = "uploads/avatars";

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default)
    {
        var webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var targetFolder = Path.Combine(webRootPath, UploadsFolder);

        if (!Directory.Exists(targetFolder))
        {
            Directory.CreateDirectory(targetFolder);
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(targetFolder, uniqueFileName);

        using (var destinationStream = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.CopyToAsync(destinationStream, cancellationToken);
        }

        return $"/{UploadsFolder}/{uniqueFileName}";
    }

    public Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
        {
            return Task.CompletedTask;
        }

        var webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var relativePath = fileUrl.TrimStart('/');
        var fullPath = Path.Combine(webRootPath, relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    public async Task<(Stream stream, string contentType)> GetFileAsync(string fileKey, CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(fileKey);
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars", fileName);

        if (!File.Exists(filePath))
        {
            throw new KeyNotFoundException("Arquivo não encontrado.");
        }

        var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        var contentType = MimeGuesser.GuessMimeType(filePath);

        return await Task.FromResult((stream, contentType));
    }
}