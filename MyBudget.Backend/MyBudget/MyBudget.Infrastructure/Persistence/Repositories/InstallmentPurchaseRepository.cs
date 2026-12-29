using Dapper;
using MyBudget.Domain.Dtos.InstallmentPurchase;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class InstallmentPurchaseRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IInstallmentPurchaseRepository
    {
        private const string SelectWithProgress = @"
            SELECT
                p.id AS Id,
                p.title AS Title,
                p.sub_category_id AS SubCategoryId,
                p.payment_card_id AS PaymentCardId,
                p.payment_method AS PaymentMethod,
                p.total_amount AS TotalAmount,
                p.installment_amount AS InstallmentAmount,
                p.installment_count AS InstallmentCount,
                p.initial_installment AS InitialInstallment,
                p.first_due_date AS FirstDueDate,
                p.observation AS Observation,
                MIN(CASE WHEN e.payment_status = 0 THEN e.installment_number END) AS CurrentInstallment,
                MIN(CASE WHEN e.payment_status = 0 THEN e.due_date END) AS NextDueDate,
                COUNT(CASE WHEN e.payment_status = 0 THEN 1 END) AS RemainingInstallments,
                COALESCE(SUM(CASE WHEN e.payment_status = 0 THEN e.amount END), 0) AS RemainingAmount
            FROM installment_purchases p
            LEFT JOIN expenses e ON e.installment_purchase_id = p.id
            WHERE p.user_id = @UserId";

        public async Task AddAsync(InstallmentPurchase purchase, CancellationToken ctx)
        {
            const string query = @"
                INSERT INTO installment_purchases
                    (id, user_id, sub_category_id, payment_card_id, payment_method, title, total_amount, installment_amount, installment_count, initial_installment, first_due_date, observation)
                VALUES
                    (@Id, @UserId, @SubCategoryId, @PaymentCardId, @PaymentMethod, @Title, @TotalAmount, @InstallmentAmount, @InstallmentCount, @InitialInstallment, @FirstDueDate, @Observation)";

            await ExecuteAsync(query, new DynamicParameters(purchase), ctx);
        }

        public async Task<IEnumerable<InstallmentPurchaseResponseDto>> GetAllAsync(Guid userId, CancellationToken ctx)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            return await QueryAsync<InstallmentPurchaseResponseDto>(SelectWithProgress + " GROUP BY p.id ORDER BY NextDueDate IS NULL, NextDueDate, p.title", parameters, ctx);
        }

        public async Task<InstallmentPurchaseResponseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);

            return await QuerySingleOrDefaultAsync<InstallmentPurchaseResponseDto>(SelectWithProgress + " AND p.id = @Id GROUP BY p.id", parameters, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, Guid userId, UpdateInstallmentPurchaseRequestDto dto, CancellationToken ctx)
        {
            const string query = @"
                UPDATE installment_purchases
                SET title = @Title, sub_category_id = @SubCategoryId, observation = @Observation
                WHERE id = @Id AND user_id = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);
            parameters.Add("@Title", dto.Title.Trim());
            parameters.Add("@SubCategoryId", dto.SubCategoryId);
            parameters.Add("@Observation", dto.Observation);

            return await ExecuteWithRowCountAsync(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = "DELETE FROM installment_purchases WHERE id = @Id AND user_id = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameters, ctx);
        }
    }
}