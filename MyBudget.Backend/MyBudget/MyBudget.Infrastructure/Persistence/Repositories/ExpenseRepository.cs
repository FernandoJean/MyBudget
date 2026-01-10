using Dapper;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;
using System.Data;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class ExpenseRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), IExpenseRepository
    {
        public async Task AddAsync(Expense expense, CancellationToken ctx)
        {
            const string query = @"INSERT INTO expenses (id, date, amount, description, payment_status, sub_category_id, observation, due_date) VALUES (@Id, @Date, @Amount, @Description, @PaymentStatus, @SubCategoryId, @Observation, @DueDate)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", expense.Id, DbType.Guid);
            parameter.Add("@Date", expense.Date, DbType.DateTime);
            parameter.Add("@Amount", expense.Amount, DbType.Decimal);
            parameter.Add("@Description", expense.Description, DbType.String);
            parameter.Add("@PaymentStatus", expense.PaymentStatus, DbType.String);
            parameter.Add("@SubCategoryId", expense.SubcategoryId, DbType.Guid);
            parameter.Add("@Observation", expense.Observation, DbType.String);
            parameter.Add("@DueDate", expense.DueDate, DbType.DateTime);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Expense>> GetAllAsync(DateTime? startDate, DateTime? endDate, CancellationToken ctx)
        {
            var query = "SELECT e.id AS Id, date AS Date, e.amount AS Amount, e.description as Description, e.payment_status AS PaymentStatus, e.sub_category_id AS SubcategoryId, sb.name AS SubcategoryName, e.observation AS Observation, e.due_date AS DueDate FROM expenses e INNER JOIN sub_categories sb ON sb.id = e.sub_category_id WHERE 1=1";

            if (startDate.HasValue)
            {
                query += " AND date >= @StartDate";
            }
            if (endDate.HasValue)
            {
                query += " AND date <= @EndDate";
            }

            query += " ORDER BY date DESC";

            var parameters = new DynamicParameters();
            parameters.Add("StartDate", startDate);
            parameters.Add("EndDate", endDate);

            return await ExecuteMultiReaderResultAsync<Expense>(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, CancellationToken ctx)
        {
            const string query = "DELETE FROM expenses WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateExpenseStatusAsync(Guid id, PaymentStatus paymentStatus, CancellationToken ctx)
        {
            const string query = "UPDATE expenses SET payment_status = @PaymentStatus WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);
            parameter.Add("@PaymentStatus", paymentStatus, DbType.String);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, UpdateExpenseRequestDto updateExpenseDto, CancellationToken ctx)
        {
            const string query = "UPDATE expenses SET date = @Date, amount = @Amount, description = @Description, payment_status = @PaymentStatus, sub_category_id = @SubCategoryId, observation = @Observation, due_date = @DueDate WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);
            parameter.Add("@Date", updateExpenseDto.Date, DbType.DateTime);
            parameter.Add("@Amount", updateExpenseDto.Amount, DbType.Decimal);
            parameter.Add("@Description", updateExpenseDto.Description, DbType.String);
            parameter.Add("@PaymentStatus", updateExpenseDto.PaymentStatus, DbType.String);
            parameter.Add("@SubCategoryId", updateExpenseDto.SubCategoryId, DbType.Guid);
            parameter.Add("@Observation", updateExpenseDto.Observation, DbType.String);
            parameter.Add("@DueDate", updateExpenseDto.DueDate, DbType.DateTime);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<Expense?> GetByIdAsync(Guid id, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, date AS Date, amount AS Amount, description AS Description, payment_status AS PaymentStatus, sub_category_id AS SubcategoryId, observation AS Observation, due_date AS DueDate FROM expenses WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await QuerySingleOrDefaultAsync<Expense>(query, parameter, ctx);
        }

        public async Task<IEnumerable<Expense>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            const string query = @"
                SELECT e.id AS Id,
                       e.date AS Date,
                       e.amount AS Amount,
                       e.description AS Description,
                       e.payment_status AS PaymentStatus,
                       e.sub_category_id AS SubcategoryId,
                       sb.name AS SubcategoryName,
                       e.observation AS Observation,
                       e.due_date AS DueDate
                FROM expenses e
                INNER JOIN sub_categories sb ON sb.id = e.sub_category_id
                WHERE e.date >= @StartDate
                  AND e.date <= @EndDate
                ORDER BY e.date ASC";

            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", startDate, DbType.DateTime);
            parameters.Add("@EndDate", endDate, DbType.DateTime);

            return await ExecuteMultiReaderResultAsync<Expense>(query, parameters, ctx);
        }

        public async Task<decimal> GetTotalExpenseAsync(int year, int month, CancellationToken ctx)
        {
            const string sql = @"SELECT COALESCE(SUM(amount), 0) FROM expenses WHERE YEAR(`date`) = @Year AND MONTH(`date`) = @Month";

            var parameters = new DynamicParameters();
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
                WHERE e.date BETWEEN @StartDate AND @EndDate
                GROUP BY c.id, c.name
                ORDER BY Total DESC;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", startDate, DbType.DateTime);
            parameters.Add("@EndDate", endDate, DbType.DateTime);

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
                WHERE e.date BETWEEN @StartDate AND @EndDate
                GROUP BY sc.id, sc.name
                ORDER BY Total DESC;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", startDate, DbType.DateTime);
            parameters.Add("@EndDate", endDate, DbType.DateTime);

            return await ExecuteMultiReaderResultAsync<SubcategoryExpenseDto>(sql, parameters, ctx);
        }

        public async Task<IEnumerable<GetUpComingBillsDto>> GetUpComingBillsAsync(CancellationToken ctx)
        {
            const string sql = @"
                SELECT
	                id AS Id,
                    description AS description,
                    due_date AS DueDate,
                    amount AS Amount
                FROM expenses
                WHERE
                    payment_status = 0
                    AND due_date IS NOT NULL
                    AND due_date <= DATE_ADD(CURDATE(), INTERVAL 3 DAY)
                ORDER BY
                    due_date ASC;
            ";

            var parameters = new DynamicParameters();

            return await ExecuteMultiReaderResultAsync<GetUpComingBillsDto>(sql, parameters, ctx);
        }
    }
}