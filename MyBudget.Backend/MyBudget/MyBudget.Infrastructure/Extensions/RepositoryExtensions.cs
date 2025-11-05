using Microsoft.Extensions.DependencyInjection;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Infrastructure.Persistence.Repositories;

namespace MyBudget.Infrastructure.Extensions
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ISubcategoryRepository, SubcategoryRepository>();
            services.AddScoped<IIncomeRepository, IncomeRepository>();
            services.AddScoped<ICashFlowRepository, CashFlowRepository>();

            return services;
        }
    }
}