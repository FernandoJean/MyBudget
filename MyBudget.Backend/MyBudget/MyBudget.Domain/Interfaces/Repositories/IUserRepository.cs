using MyBudget.Domain.Entities;

namespace MyBudget.Domain.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken ctx);

        Task<User?> GetByEmailAsync(string email, CancellationToken ctx);

        Task<User?> GetByIdAsync(Guid id, CancellationToken ctx);

        Task UpdateAsync(User user, CancellationToken ctx);
    }
}