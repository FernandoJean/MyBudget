using Dapper;
using MyBudget.Domain.Dtos.PaymentCard;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class PaymentCardRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IPaymentCardRepository
    {
        public async Task<IEnumerable<PaymentCardResponseDto>> GetAllByUserIdAsync(Guid userId, CancellationToken ctx)
        {
            const string sql = @"
                SELECT
                    id AS Id,
                    name AS Name,
                    color AS Color,
                    is_active AS IsActive
                FROM payment_cards
                WHERE user_id = @UserId
                ORDER BY name;";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            return await ExecuteMultiReaderResultAsync<PaymentCardResponseDto>(sql, parameters, ctx);
        }

        public async Task<PaymentCardResponseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string sql = @"
                SELECT
                    id AS Id,
                    name AS Name,
                    color AS Color,
                    is_active AS IsActive
                FROM payment_cards
                WHERE id = @Id AND user_id = @UserId;";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);

            return await QuerySingleOrDefaultAsync<PaymentCardResponseDto>(sql, parameters, ctx);
        }

        public async Task AddAsync(PaymentCard paymentCard, CancellationToken ctx)
        {
            const string sql = @"
                INSERT INTO payment_cards (id, user_id, name, color, is_active)
                VALUES (@Id, @UserId, @Name, @Color, @IsActive);";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", paymentCard.Id);
            parameters.Add("@UserId", paymentCard.UserId);
            parameters.Add("@Name", paymentCard.Name);
            parameters.Add("@Color", paymentCard.Color);
            parameters.Add("@IsActive", paymentCard.IsActive);

            await ExecuteAsync(sql, parameters, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, Guid userId, UpdatePaymentCardRequestDto dto, CancellationToken ctx)
        {
            const string sql = @"
                UPDATE payment_cards
                SET name = @Name,
                    color = @Color,
                    is_active = @IsActive
                WHERE id = @Id AND user_id = @UserId;";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);
            parameters.Add("@Name", dto.Name);
            parameters.Add("@Color", dto.Color);
            parameters.Add("@IsActive", dto.IsActive);

            return await ExecuteWithRowCountAsync(sql, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string sql = "DELETE FROM payment_cards WHERE id = @Id AND user_id = @UserId;";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(sql, parameters, ctx);
        }
    }
}