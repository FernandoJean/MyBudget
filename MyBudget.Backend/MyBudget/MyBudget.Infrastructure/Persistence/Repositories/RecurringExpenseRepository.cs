using Dapper;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class RecurringExpenseRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IRecurringExpenseRepository
    {
        public async Task AddAsync(RecurringExpense recurringExpense, CancellationToken ctx)
        {
            const string query = @"
                INSERT INTO recurring_expenses
                    (id, user_id, sub_category_id, title, amount_type, base_amount, due_day, observation, is_active, created_at, updated_at)
                VALUES
                    (@Id, @UserId, @SubCategoryId, @Title, @AmountType, @BaseAmount, @DueDay, @Observation, @IsActive, @CreatedAt, @UpdatedAt)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", recurringExpense.Id);
            parameter.Add("@UserId", recurringExpense.UserId);
            parameter.Add("@SubCategoryId", recurringExpense.SubCategoryId);
            parameter.Add("@Title", recurringExpense.Title);
            parameter.Add("@AmountType", recurringExpense.AmountType);
            parameter.Add("@BaseAmount", recurringExpense.BaseAmount);
            parameter.Add("@DueDay", recurringExpense.DueDay);
            parameter.Add("@Observation", recurringExpense.Observation);
            parameter.Add("@IsActive", recurringExpense.IsActive);
            parameter.Add("@CreatedAt", recurringExpense.CreatedAt);
            parameter.Add("@UpdatedAt", recurringExpense.UpdatedAt);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateAsync(RecurringExpense recurringExpense, CancellationToken ctx)
        {
            const string query = @"
                UPDATE recurring_expenses
                SET title = @Title,
                    sub_category_id = @SubCategoryId,
                    amount_type = @AmountType,
                    base_amount = @BaseAmount,
                    due_day = @DueDay,
                    observation = @Observation,
                    is_active = @IsActive,
                    updated_at = @UpdatedAt
                WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", recurringExpense.Id);
            parameter.Add("@UserId", recurringExpense.UserId);
            parameter.Add("@SubCategoryId", recurringExpense.SubCategoryId);
            parameter.Add("@Title", recurringExpense.Title);
            parameter.Add("@AmountType", recurringExpense.AmountType);
            parameter.Add("@BaseAmount", recurringExpense.BaseAmount);
            parameter.Add("@DueDay", recurringExpense.DueDay);
            parameter.Add("@Observation", recurringExpense.Observation);
            parameter.Add("@IsActive", recurringExpense.IsActive);
            parameter.Add("@UpdatedAt", recurringExpense.UpdatedAt);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<RecurringExpense?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = @"
                SELECT
                    id AS Id,
                    user_id AS UserId,
                    sub_category_id AS SubCategoryId,
                    title AS Title,
                    amount_type AS AmountType,
                    base_amount AS BaseAmount,
                    due_day AS DueDay,
                    is_active AS IsActive,
                    created_at AS CreatedAt,
                    updated_at AS UpdatedAt
                FROM recurring_expenses
                WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);

            return await QuerySingleOrDefaultAsync<RecurringExpense>(query, parameter, ctx);
        }

        public async Task<IEnumerable<RecurringExpense>> GetAllActiveByUserIdAsync(Guid userId, CancellationToken ctx)
        {
            const string query = @"
                SELECT
                    id AS Id,
                    user_id AS UserId,
                    sub_category_id AS SubCategoryId,
                    title AS Title,
                    amount_type AS AmountType,
                    base_amount AS BaseAmount,
                    due_day AS DueDay,
                    observation AS Observation,
                    is_active AS IsActive,
                    created_at AS CreatedAt,
                    updated_at AS UpdatedAt
                FROM recurring_expenses
                WHERE user_id = @UserId AND is_active = 1
                ORDER BY due_day ASC";

            var parameter = new DynamicParameters();
            parameter.Add("@UserId", userId);

            return await ExecuteMultiReaderResultAsync<RecurringExpense>(query, parameter, ctx);
        }

        public async Task<decimal> GetMovingAverageAmountAsync(Guid recurringExpenseId, int monthsCount, CancellationToken ctx)
        {
            const string query = @"
                SELECT COALESCE(AVG(amount), 0)
                FROM (
                    SELECT amount
                    FROM expenses
                    WHERE recurring_expense_id = @RecurringExpenseId
                    ORDER BY transaction_date DESC
                    LIMIT @MonthsCount
                ) AS recent_expenses";

            var parameters = new DynamicParameters();
            parameters.Add("@RecurringExpenseId", recurringExpenseId);
            parameters.Add("@MonthsCount", monthsCount);

            return await QuerySingleOrDefaultAsync<decimal>(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = @"
                DELETE FROM recurring_expenses
                WHERE id = @Id AND user_id = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameters, ctx);
        }
    }
}