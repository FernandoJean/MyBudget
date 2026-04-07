using MyBudget.Domain.Dtos.Auth;

namespace MyBudget.Application.UseCases.Auth.Interfaces
{
    public interface IAuthenticateUserUseCase
    {
        Task<AuthResponseDto> Authenticate(LoginRequestDto loginRequestDto, CancellationToken ctx);
    }
}