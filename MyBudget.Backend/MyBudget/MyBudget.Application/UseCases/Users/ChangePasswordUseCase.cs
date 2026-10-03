using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Users.Exceptions;
using MyBudget.Application.UseCases.Users.Interfaces;
using MyBudget.Domain.Dtos.User;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Users
{
    public sealed class ChangePasswordUseCase(
        IUserRepository userRepository,
        ICurrentUserService currentUserService,
        IPasswordHasher passwordHasher) : IChangePasswordUseCase
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;

        public async Task ChangePassword(ChangePasswordRequestDto request, CancellationToken ctx = default)
        {
            var userId = _currentUserService.GetUserId();

            var user = await _userRepository.GetByIdAsync(userId, ctx) ?? throw new UserNotFoundException(userId);

            var isCurrentPasswordValid = _passwordHasher.Verify(request.CurrentPassword, user.PasswordHash);

            if (!isCurrentPasswordValid)
            {
                throw new InvalidCurrentPasswordException();
            }

            if (_passwordHasher.Verify(request.NewPassword, user.PasswordHash))
            {
                throw new NewPasswordSameAsCurrentException();
            }

            var newPasswordHash = _passwordHasher.Hash(request.NewPassword);
            user.UpdatePassword(newPasswordHash);

            await _userRepository.UpdateAsync(user, ctx);
        }
    }
}