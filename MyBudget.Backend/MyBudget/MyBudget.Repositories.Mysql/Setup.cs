namespace MyBudget.Repositories.Mysql
{
    using Microsoft.Extensions.DependencyInjection;
    using MyBudget.Domain.Interfaces.Repositories;
    using MyBudget.Repositories.Mysql.Repositories;

    public static class Setup
    {
        public static IServiceCollection AddMysqlServer(this IServiceCollection services, string connectionString)
        {
            var mysqlConfiguration = new MysqlConfiguration(connectionString);

            services.AddSingleton(mysqlConfiguration);

            return services;
        }

        public static IServiceCollection AddRepositoriesMysql(this IServiceCollection services)
        {
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
            services.AddScoped<IIncomeRepository, IncomeRepository>();

            return services;
        }
    }
}
