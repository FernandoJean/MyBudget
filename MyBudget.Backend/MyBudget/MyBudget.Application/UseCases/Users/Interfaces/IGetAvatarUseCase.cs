using MyBudget.Domain.Dtos.User;

namespace MyBudget.Application.UseCases.Users.Interfaces;

public interface IGetAvatarUseCase
{
    Task<AvatarFileResponseDto?> GetAvatarAsync(Guid userId, CancellationToken ctx);
}