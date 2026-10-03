using MyBudget.Domain.Dtos.User;

namespace MyBudget.Application.UseCases.Users.Interfaces
{
    public interface IChangePasswordUseCase
    {
        Task ChangePassword(ChangePasswordRequestDto request, CancellationToken ctx = default);
    }
}