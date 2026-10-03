using Dapper;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class UserRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IUserRepository
    {
        public async Task AddAsync(User user, CancellationToken ctx)
        {
            const string query = @"INSERT INTO users (id, name, email, password_hash) VALUES (@Id, @Name, @Email, @PassordHash)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", user.Id);
            parameter.Add("@Name", user.Name);
            parameter.Add("@Email", user.Email);
            parameter.Add("@PassordHash", user.PasswordHash);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ctx)
        {
            var query = @"
                SELECT
                    u.id AS Id,
                    u.name AS Name,
                    u.email AS Email,
                    u.password_hash AS PasswordHash,
                    u.is_active AS IsActive,
                    u.created_at AS CreatedAt
                FROM users u
                WHERE u.email = @Email";

            var parameters = new DynamicParameters();
            parameters.Add("Email", email);

            return await QuerySingleOrDefaultAsync<User>(query, parameters, ctx);
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ctx)
        {
            const string query = @"
                SELECT
                    u.id AS Id,
                    u.name AS Name,
                    u.email AS Email,
                    u.password_hash AS PasswordHash,
                    u.phone AS Phone,
                    u.birth_date AS BirthDate,
                    u.gender AS Gender,
                    u.avatar_url AS AvatarUrl,
                    u.is_active AS IsActive,
                    u.created_at AS CreatedAt,
                    u.updated_at AS UpdatedAt
                FROM users u
                WHERE u.id = @Id";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            return await QuerySingleOrDefaultAsync<User>(query, parameters, ctx);
        }

        public async Task UpdateAsync(User user, CancellationToken ctx)
        {
            const string query = @"
                UPDATE users
                SET
                    name = @Name,
                    password_hash = @PasswordHash,
                    phone = @Phone,
                    birth_date = @BirthDate,
                    gender = @Gender,
                    avatar_url = @AvatarUrl,
                    updated_at = @UpdatedAt
                WHERE id = @Id";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", user.Id);
            parameters.Add("@Name", user.Name);
            parameters.Add("@PasswordHash", user.PasswordHash);
            parameters.Add("@Phone", user.Phone);
            parameters.Add("@BirthDate", user.BirthDate);
            parameters.Add("@Gender", user.Gender);
            parameters.Add("@AvatarUrl", user.AvatarUrl);
            parameters.Add("@UpdatedAt", user.UpdatedAt);

            await ExecuteAsync(query, parameters, ctx);
        }
    }
}