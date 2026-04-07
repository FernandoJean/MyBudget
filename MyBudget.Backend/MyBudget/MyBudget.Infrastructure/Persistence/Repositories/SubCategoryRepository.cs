using Dapper;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class SubcategoryRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), ISubcategoryRepository
    {
        public async Task AddAsync(SubCategory subCategory, CancellationToken ctx)
        {
            const string query = @"INSERT INTO sub_categories (id, user_id, name, category_id) VALUES (@Id, @UserId, @Name, @CategoryId)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", subCategory.Id);
            parameter.Add("@UserId", subCategory.UserId);
            parameter.Add("@Name", subCategory.Name);
            parameter.Add("@CategoryId", subCategory.CategoryId);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<SubCategory>> GetAllAsync(Guid userId, CancellationToken ctx)
        {
            const string query = @"SELECT
                                    sb.id AS Id,
                                    sb.name AS Name,
                                    sb.category_id AS CategoryId,
                                    c.name AS CategoryName
                                FROM sub_categories sb
                                INNER JOIN categories c ON c.id = sb.category_id
                                WHERE sb.user_id = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);

            return await QueryAsync<SubCategory>(query, parameters, ctx);
        }

        public async Task<int> UpdateAsync(Guid id, Guid userId, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            const string query = "UPDATE sub_categories SET name = @Name, category_id = @CategoryId WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@Name", updateSubcategoryDto.Name);
            parameter.Add("@CategoryId", updateSubcategoryDto.CategoryId);
            parameter.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, Guid userId, CancellationToken ctx)
        {
            const string query = "DELETE FROM sub_categories WHERE id = @Id AND user_id = @UserId";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id);
            parameter.Add("@UserId", userId);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<SubcategoryResponseDto>> GetSubcategoryByCategoryIdAsync(Guid categoryId, Guid userId, CancellationToken ctx)
        {
            const string query = @"
                SELECT
                    sc.id AS Id,
                    sc.name AS Name,
                    c.id AS CategoryId,
                    c.name AS CategoryName
                FROM sub_categories sc
                INNER JOIN categories c ON c.id = sc.category_id
                WHERE sc.category_id = @CategoryId
                AND sc.user_id = @UserId
                ORDER BY sc.name;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@CategoryId", categoryId);
            parameters.Add("@UserId", userId);

            return await ExecuteMultiReaderResultAsync<SubcategoryResponseDto>(query, parameters, ctx);
        }
    }
}