namespace MyBudget.Repositories.Mysql.Repositories
{
    using Dapper;
    using MyBudget.Domain.Dtos.Category;
    using MyBudget.Domain.Entities;
    using MyBudget.Domain.Interfaces.Repositories;
    using System.Data;
    using System.Diagnostics.CodeAnalysis;

    [ExcludeFromCodeCoverage]
    public class CategoryRepository : MysqlBase, ICategoryRepository
    {
        public CategoryRepository(MysqlConfiguration mysqlConfiguration) : base(mysqlConfiguration.ConnectionString)
        {
        }

        public async Task InsertCategory(Category category, CancellationToken ctx)
        {
            const string query = @"INSERT INTO categories (id, name) VALUES (@Id, @Name)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", category.Id, DbType.Guid);
            parameter.Add("@Name", category.Name, DbType.String);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<Category>> GetAllCategories( CancellationToken ctx)
        {
            var query = "SELECT id AS Id, name AS Name FROM categories";

            var parameters = new DynamicParameters();

            return await ExecuteMultiReaderResultAsync<Category>(query, parameters, ctx);
        }

        public async Task<int> Delete(Guid id, CancellationToken ctx)
        {
            const string query = "DELETE FROM categories WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);

            return await ExecuteAsyncWithRowCount(query, parameter, ctx);
        }

        public async Task<int> Put(Guid id, UpdateCategoryDto updateCategoryDto, CancellationToken ctx)
        {
            const string query = "UPDATE categories SET name = @Name WHERE id = @Id";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", id, DbType.Guid);
            parameter.Add("@Name", updateCategoryDto.Name, DbType.String);

            return await ExecuteAsyncWithRowCount(query, parameter, ctx);
        }
    }
}
