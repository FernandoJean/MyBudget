using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Users.Exceptions;
using MyBudget.Application.UseCases.Users.Interfaces;
using MyBudget.Domain.Dtos.User;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Users
{
    public sealed class GetUserProfileUseCase(
        IUserRepository userRepository,
        ICurrentUserService currentUserService) : IGetUserProfileUseCase
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<UserProfileResponseDto> GetUserProfile(CancellationToken ctx = default)
        {
            var userId = _currentUserService.GetUserId();

            var user = await _userRepository.GetByIdAsync(userId, ctx)
                ?? throw new UserNotFoundException(userId);

            return new UserProfileResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                AvatarUrl = user.AvatarUrl,
                CreatedAt = user.CreatedAt
            };
        }
    }
}