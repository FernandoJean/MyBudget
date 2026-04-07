using MyBudget.Domain.Dtos.User;

namespace MyBudget.Application.UseCases.Users.Interfaces
{
    public interface ICreateUserUseCase
    {
        Task<UserResponseDto> CreateUser(CreateUserRequestDto createUserDto, CancellationToken ctx);
    }
}