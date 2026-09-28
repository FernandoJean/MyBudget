using MyBudget.Domain.Dtos.User;

namespace MyBudget.Application.UseCases.Users.Interfaces
{
    public interface IUpdateUserProfileUseCase
    {
        Task<UserProfileResponseDto> UpdateUserProfile(UpdateUserProfileRequestDto updateProfileDto, CancellationToken ctx);
    }
}