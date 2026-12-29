using Dapper;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class ExpenseRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IExpenseRepository
    {
        public async Task AddAsync(Expense expense, CancellationToken ctx)
        {
            const string query = @"
                INSERT INTO expenses
                    (id, user_id, recurring_expense_id, installment_purchase_id, installment_number, payment_card_id, transaction_date, amount, description, payment_status, payment_method, sub_category_id, observation, due_date)
                VALUES
                    (@Id, @UserId, @RecurringExpenseId, @InstallmentPurchaseId, @InstallmentNumber, @PaymentCardId, @TransactionDate, @Amount, @Description, @PaymentStatus, @PaymentMethod, @SubCategoryId, @Observation, @DueDate)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", expense.Id);
            parameter.Add("@UserId", expense.UserId);
            parameter.Add("@RecurringExpenseId", expense.RecurringExpenseId);
            parameter.Add("@PaymentCardId", expense.PaymentCardId);
            parameter.Add("@TransactionDate", expense.TransactionDate);
            parameter.Add("@Amount", expense.Amount);
            parameter.Add("@Description", expense.Description);
            parameter.Add("@PaymentStatus", expense.PaymentStatus);
            parameter.Add("@PaymentMethod", expense.PaymentMethod);
            parameter.Add("@SubCategoryId", expense.SubcategoryId);
            parameter.Add("@Observation", expense.Observation);
            parameter.Add("@DueDate", expense.DueDate);
            parameter.Add("@InstallmentPurchaseId", expense.InstallmentPurchaseId);
            parameter.Add("@InstallmentNumber", expense.InstallmentNumber);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Expense>> GetAllAsync(Guid userId, DateTime? startDate, DateTime? endDate, CancellationToken ctx)
        {
            var query = @"
                SELECT
                    e.id AS Id,
                    e.user_id AS UserId,
                    e.recurring_expense_id AS RecurringExpenseId,
                    e.installment_purchase_id AS InstallmentPurchaseId,
                    e.installment_number AS InstallmentNumber,
                    e.payment_card_id AS PaymentCardId, -- <--- Adicionado aqui
                    e.transaction_date AS TransactionDate,
                    e.amount AS Amount,
                    e.description AS Description,
                    e.payment_status AS PaymentStatus,
                    e.payment_method AS PaymentMethod,
                    e.sub_category_id AS SubcategoryId,
                    sb.name AS SubcategoryName,
                    e.observation AS Observation,
                    e.due_date AS DueDate
                FROM expenses e
                INNER JOIN sub_categories sb ON sb.id = e.sub_category_id
                WHERE sb.user_id = @UserId";

            if (startDate.HasValue)
            {
                query += " AND e.transaction_date >= @StartDate";
            }
            if (endDate.HasValue)
            {
                query += " AND e.transaction_date <= @EndDate";
            }

            query += " ORDER BY e.transaction_date DESC";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@StartDate", startDate);
            parameters.Add("@EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<Expense>(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = "DELETE FROM expenses WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateExpenseStatusAsync(Guid id, Guid userId, PaymentStatus paymentStatus, CancellationToken ctx)
        {
            const string query = "UPDATE expenses SET payment_status = @PaymentStatus WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);
            parameter.Add("@PaymentStatus", paymentStatus);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, Guid userId, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            const string query = @"
                UPDATE expenses
                SET transaction_date = @TransactionDate,
                    amount = @Amount,
                    description = @Description,
                    payment_status = @PaymentStatus,
                    payment_method = @PaymentMethod,
                    payment_card_id = @PaymentCardId,
                    sub_category_id = @SubCategoryId,
                    observation = @Observation,
                    due_date = @DueDate
                WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);
            parameter.Add("@TransactionDate", updateExpenseDto.TransactionDate);
            parameter.Add("@Amount", updateExpenseDto.Amount);
            parameter.Add("@Description", updateExpenseDto.Description);
            parameter.Add("@PaymentStatus", updateExpenseDto.PaymentStatus);
            parameter.Add("@PaymentMethod", updateExpenseDto.PaymentMethod);
            parameter.Add("@PaymentCardId", updateExpenseDto.PaymentCardId);
            parameter.Add("@SubCategoryId", updateExpenseDto.SubCategoryId);
            parameter.Add("@Observation", updateExpenseDto.Observation);
            parameter.Add("@DueDate", updateExpenseDto.DueDate);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<Expense?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = @"
                SELECT
                    id AS Id,
                    user_id AS UserId,
                    recurring_expense_id AS RecurringExpenseId,
                    installment_purchase_id AS InstallmentPurchaseId,
                    installment_number AS InstallmentNumber,
                    payment_card_id AS PaymentCardId,
                    transaction_date AS TransactionDate,
                    amount AS Amount,
                    description AS Description,
                    payment_status AS PaymentStatus,
                    payment_method AS PaymentMethod,
                    sub_category_id AS SubcategoryId,
                    observation AS Observation,
                    due_date AS DueDate
                FROM expenses
                WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);

            return await QuerySingleOrDefaultAsync<Expense>(query, parameter, ctx);
        }

        public async Task<IEnumerable<Expense>> GetByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            const string query = @"
                SELECT
                    e.id AS Id,
                    e.user_id AS UserId,
                    e.recurring_expense_id AS RecurringExpenseId,
                    e.installment_purchase_id AS InstallmentPurchaseId,
                    e.installment_number AS InstallmentNumber,
                    e.payment_card_id AS PaymentCardId,
                    e.transaction_date AS TransactionDate,
                    e.amount AS Amount,
                    e.description AS Description,
                    e.payment_status AS PaymentStatus,
                    e.payment_method AS PaymentMethod,
                    e.sub_category_id AS SubcategoryId,
                    sb.name AS SubcategoryName,
                    e.observation AS Observation,
                    e.due_date AS DueDate
                FROM expenses e
                INNER JOIN sub_categories sb ON sb.id = e.sub_category_id
                WHERE e.user_id = @UserId
                  AND e.transaction_date >= @StartDate
                  AND e.transaction_date <= @EndDate
                ORDER BY e.transaction_date ASC";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@StartDate", startDate);
            parameters.Add("@EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<Expense>(query, parameters, ctx);
        }

        public async Task<decimal> GetTotalExpenseAsync(Guid userId, int year, int month, CancellationToken ctx)
        {
            const string sql = @"SELECT COALESCE(SUM(amount), 0) FROM expenses WHERE user_id = @UserId AND YEAR(`transaction_date`) = @Year AND MONTH(`transaction_date`) = @Month";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@Year", year);
            parameters.Add("@Month", month);

            return await QuerySingleOrDefaultAsync<decimal>(sql, parameters, ctx);
        }

        public async Task<IEnumerable<CategoryExpenseDto>> GetExpensesByCategoryAsync(DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            const string sql = @"
                SELECT
                    c.id AS categoryId,
                    c.name AS categoryName,
                    SUM(e.amount) AS Total
                FROM expenses e
                INNER JOIN sub_categories sc ON sc.id = e.sub_category_id
                INNER JOIN categories c ON c.id = sc.category_id
                WHERE e.transaction_date BETWEEN @StartDate AND @EndDate
                GROUP BY c.id, c.name
                ORDER BY Total DESC;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", startDate);
            parameters.Add("@EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<CategoryExpenseDto>(sql, parameters, ctx);
        }

        public async Task<IEnumerable<SubcategoryExpenseDto>> GetExpensesBySubcategoryAsync(DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            const string sql = @"
                SELECT
                    sc.id AS subcategoryId,
                    sc.name AS subcategoryName,
                    SUM(e.amount) AS Total
                FROM expenses e
                INNER JOIN sub_categories sc ON sc.id = e.sub_category_id
                WHERE e.transaction_date BETWEEN @StartDate AND @EndDate
                GROUP BY sc.id, sc.name
                ORDER BY Total DESC;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", startDate);
            parameters.Add("@EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<SubcategoryExpenseDto>(sql, parameters, ctx);
        }

        public async Task<IEnumerable<GetUpComingBillsDto>> GetUpComingBillsAsync(Guid userId, CancellationToken ctx)
        {
            const string sql = @"
                SELECT
                    id AS Id,
                    description AS description,
                    due_date AS DueDate,
                    amount AS Amount,
                    payment_method AS PaymentMethod -- <--- Adicionado (caso queira exibir na listagem de próximas contas)
                FROM expenses
                WHERE
                    payment_status = 0
                    AND due_date IS NOT NULL
                    AND due_date <= DATE_ADD(CURDATE(), INTERVAL 3 DAY)
                    AND user_id = @UserId
                ORDER BY
                    due_date ASC;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            return await ExecuteMultiReaderResultAsync<GetUpComingBillsDto>(sql, parameters, ctx);
        }

        public async Task<IEnumerable<Guid>> GetMaterializedRecurringIdsAsync(Guid userId, int year, int month, CancellationToken ctx)
        {
            const string query = @"
                SELECT DISTINCT recurring_expense_id
                FROM expenses
                WHERE user_id = @UserId
                  AND recurring_expense_id IS NOT NULL
                  AND YEAR(due_date) = @Year
                  AND MONTH(due_date) = @Month";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@Year", year);
            parameters.Add("@Month", month);

            var result = await ExecuteMultiReaderResultAsync<Guid?>(query, parameters, ctx);

            return result.Where(id => id.HasValue).Select(id => id!.Value);
        }

        public async Task<IEnumerable<Expense>> GetByInstallmentPurchaseIdAsync(Guid installmentPurchaseId, Guid userId, CancellationToken ctx)
        {
            const string query = @"
                SELECT
                    id AS Id,
                    user_id AS UserId,
                    installment_purchase_id AS InstallmentPurchaseId,
                    installment_number AS InstallmentNumber,
                    payment_card_id AS PaymentCardId,
                    transaction_date AS TransactionDate,
                    amount AS Amount,
                    description AS Description,
                    payment_status AS PaymentStatus,
                    payment_method AS PaymentMethod,
                    sub_category_id AS SubcategoryId,
                    observation AS Observation,
                    due_date AS DueDate
                FROM expenses
                WHERE installment_purchase_id = @Id AND user_id = @UserId
                ORDER BY installment_number";

            var parameters = new DynamicParameters();
            parameters.Add("@Id", installmentPurchaseId);
            parameters.Add("@UserId", userId);

            return await QueryAsync<Expense>(query, parameters, ctx);
        }
    }
}