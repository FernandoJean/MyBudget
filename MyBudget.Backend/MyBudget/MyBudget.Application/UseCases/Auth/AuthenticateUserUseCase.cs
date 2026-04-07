using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Auth.Exceptions;
using MyBudget.Application.UseCases.Auth.Interfaces;
using MyBudget.Domain.Dtos.Auth;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Auth
{
    public sealed class AuthenticateUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService) : IAuthenticateUserUseCase
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly ITokenService _tokenService = tokenService;

        public async Task<AuthResponseDto> Authenticate(LoginRequestDto loginRequestDto, CancellationToken ctx)
        {
            var normalizedEmail = loginRequestDto.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(normalizedEmail, ctx);

            if (user is null || !_passwordHasher.Verify(loginRequestDto.Password, user.PasswordHash))
            {
                throw new InvalidCredentialsException();
            }

            if (!user.IsActive)
            {
                throw new InvalidCredentialsException();
            }

            var (token, expiresAt) = _tokenService.GenerateAccessToken(user.Id, user.Email);

            return new AuthResponseDto
            {
                AccessToken = token,
                ExpiresAt = expiresAt
            };
        }
    }
}