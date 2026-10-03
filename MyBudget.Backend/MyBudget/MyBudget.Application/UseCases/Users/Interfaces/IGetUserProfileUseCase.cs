using MyBudget.Domain.Dtos.User;

namespace MyBudget.Application.UseCases.Users.Interfaces
{
    public interface IGetUserProfileUseCase
    {
        Task<UserProfileResponseDto> GetUserProfile(CancellationToken ctx = default);
    }
}