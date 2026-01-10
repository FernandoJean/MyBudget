using Dapper;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;
using System.Data;

namespace MyBudget.Infrastructure.Persistence.Repositories
{
    public sealed class SubcategoryRepository(DatabaseConnection databaseConnection) : MysqlBase(databaseConnection), ISubcategoryRepository
    {
        public async Task AddAsync(SubCategory subCategory, CancellationToken ctx)
        {
            const string query = @"INSERT INTO sub_categories (id, name, category_id) VALUES (@Id, @Name, @CategoryId)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", subCategory.Id, DbType.Guid);
            parameter.Add("@Name", subCategory.Name, DbType.String);
            parameter.Add("@CategoryId", subCategory.CategoryId, DbType.Guid);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<SubCategory>> GetAllAsync(CancellationToken ctx)
        {
            const string query = @"SELECT sb.id AS Id, sb.name AS Name, sb.category_id AS CategoryId, c.name AS CategoryName FROM sub_categories sb INNER JOIN categories c ON c.id = sb.category_id";

            return await QueryAsync<SubCategory>(query, new DynamicParameters(), ctx);
        }

        public async Task<int> UpdateAsync(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx)
        {
            const string query = "UPDATE sub_categories SET name = @Name, category_id = @CategoryId WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);
            parameter.Add("@Name", updateSubcategoryDto.Name, DbType.String);
            parameter.Add("@CategoryId", updateSubcategoryDto.CategoryId, DbType.Guid);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<int> DeleteAsync(Guid id, CancellationToken ctx)
        {
            const string query = "DELETE FROM sub_categories WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await ExecuteWithRowCountAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<SubcategoryResponseDto>> GetSubcategoryByCategoryIdAsync(Guid categoryId, CancellationToken ctx)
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
                ORDER BY sc.name;
            ";

            var parameters = new DynamicParameters();
            parameters.Add("@CategoryId", categoryId, DbType.Guid);

            return await ExecuteMultiReaderResultAsync<SubcategoryResponseDto>(query, parameters, ctx);
        }
    }
}