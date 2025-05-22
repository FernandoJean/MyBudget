namespace MyBudget.Repositories.Mysql.Repositories
{
    using Dapper;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Interfaces.Repositories;
    using System.Collections.Generic;
    using System.Data;
    using System.Diagnostics.CodeAnalysis;

    [ExcludeFromCodeCoverage]
    public class SubCategoryRepository : MysqlBase, ISubCategoryRepository
    {
        public SubCategoryRepository(MysqlConfiguration mysqlConfiguration) : base(mysqlConfiguration.ConnectionString)
        {
        }

        public async Task InsertSubCategory(SubCategory subCategory, CancellationToken ctx)
        {
            const string query = @"INSERT INTO sub_categories (id, name, category_id) VALUES (@Id, @Name, @CategoryId)";

            var parameter = new DynamicParameters();
            parameter.Add("@Id", subCategory.Id, DbType.Guid);
            parameter.Add("@Name", subCategory.Name, DbType.String);
            parameter.Add("@CategoryId", subCategory.CategoryId, DbType.Guid);

            await ExecuteAsync(query, parameter, ctx);
        }

        public async Task<IEnumerable<SubCategory>> GetAll(CancellationToken ctx)
        {
            const string query = @"SELECT id AS Id, name AS Name, category_id AS CategoryId FROM sub_categories";

            return await QueryAsync<SubCategory>(query, new DynamicParameters(), ctx);
        }
    }
}
