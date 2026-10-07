using MyBudget.Application.UseCases.Users.Interfaces;
using MyBudget.Domain.Dtos.User;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Users;

public class GetAvatarUseCase(IUserRepository userRepository, IFileStorageService fileStorageService) : IGetAvatarUseCase
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IFileStorageService _fileStorageService = fileStorageService;

    public async Task<AvatarFileResponseDto?> GetAvatarAsync(Guid userId, CancellationToken ctx)
    {
        var user = await _userRepository.GetByIdAsync(userId, ctx);

        if (user == null || string.IsNullOrWhiteSpace(user.AvatarUrl))
        {
            return null;
        }

        var (stream, contentType) = await _fileStorageService.GetFileAsync(user.AvatarUrl, ctx);

        return new AvatarFileResponseDto(stream, contentType);
    }
}