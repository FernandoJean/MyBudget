namespace MyBudget.Application.UseCases.Users.Interfaces;

public interface IUploadAvatarUseCase
{
    Task<string> UploadAvatarAsync(Stream fileStream, string fileName, long length, CancellationToken cancellationToken);
}