using Dapper;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class CategoryRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), ICategoryRepository
    {
        public async Task AddAsync(Category category, CancellationToken ctx)
        {
            const string query = @"INSERT INTO categories (id, user_id, name) VALUES (@Id, @UserId, @Name)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", category.Id);
            parameter.Add("@UserId", category.UserId);
            parameter.Add("@Name", category.Name);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Category>> GetAllAsync(Guid userId, CancellationToken ctx)
        {
            var query = @"
                SELECT
                    c.id AS Id,
                    c.name AS Name,
                    COUNT(sc.id) AS SubCategoryCount
                FROM categories c
                LEFT JOIN sub_categories sc ON sc.category_id = c.id
                WHERE c.user_id = @UserId
                GROUP BY c.id, c.name
                ORDER BY c.name;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            return await ExecuteMultiReaderResultAsync<Category>(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = "DELETE FROM categories WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, Guid userId, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx)
        {
            const string query = "UPDATE categories SET name = @Name WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);
            parameter.Add("@Name", updateCategoryDto.Name);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<Category?> GetByIdAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, name AS Name FROM categories WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);

            return await QuerySingleOrDefaultAsync<Category>(query, parameter, ctx);
        }
    }
}