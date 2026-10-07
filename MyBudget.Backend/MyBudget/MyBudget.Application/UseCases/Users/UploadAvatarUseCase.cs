using MyBudget.Application.Helpers;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Users.Exceptions;
using MyBudget.Application.UseCases.Users.Interfaces;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Users
{
    public class UploadAvatarUseCase(IUserRepository userRepository, IFileStorageService fileStorageService, ICurrentUserService currentUserService) : IUploadAvatarUseCase
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<string> UploadAvatarAsync(Stream fileStream, string fileName, long length, CancellationToken cancellationToken)
        {
            FileValidation.ValidateImage(fileStream, fileName, length);

            var userId = _currentUserService.GetUserId();

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken) ?? throw new UserNotFoundException(userId);

            if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
            {
                await _fileStorageService.DeleteFileAsync(user.AvatarUrl, cancellationToken);
            }

            var avatarUrl = await _fileStorageService.UploadFileAsync(fileStream, fileName, cancellationToken);

            user.UpdateAvatar(avatarUrl);
            await _userRepository.UpdateAsync(user, cancellationToken);

            return avatarUrl;
        }
    }
}