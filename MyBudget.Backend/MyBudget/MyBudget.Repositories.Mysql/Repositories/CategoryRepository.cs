namespace MyBudget.Repositories.Mysql.Repositories
{
    using Dapper;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Interfaces.Repositories;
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
    }
}
