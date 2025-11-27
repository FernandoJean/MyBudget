using Dapper;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;
using System.Data;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class CategoryRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), ICategoryRepository
    {
        public async Task AddAsync(Category category, CancellationToken ctx)
        {
            const string query = @"INSERT INTO categories (id, name) VALUES (@Id, @Name)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", category.Id, DbType.Guid);
            parameter.Add("@Name", category.Name, DbType.String);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken ctx)
        {
            var query = @"
                SELECT 
                    c.id AS Id,
                    c.name AS Name,
                    COUNT(sc.id) AS SubCategoryCount
                FROM categories c
                LEFT JOIN sub_categories sc ON sc.category_id = c.id
                GROUP BY c.id, c.name
                ORDER BY c.name;
            ";

            var parameters = new DynamicParameters();

            return await ExecuteMultiReaderResultAsync<Category>(query, parameters, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, CancellationToken ctx)
        {
            const string query = "DELETE FROM categories WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await ExecuteAsyncWithRowCount(query, parameter, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx)
        {
            const string query = "UPDATE categories SET name = @Name WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);
            parameter.Add("@Name", updateCategoryDto.Name, DbType.String);

            return await ExecuteAsyncWithRowCount(query, parameter, ctx);
        }

        public async Task<Category?> GetByIdAsync(Guid id, CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, name AS Name FROM categories WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await QuerySingleOrDefaultAsync<Category>(query, parameter, ctx);
        }
    }
}