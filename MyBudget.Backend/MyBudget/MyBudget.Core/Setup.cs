namespace MyBudget.Core
{
    using Microsoft.Extensions.DependencyInjection;
    using MyBudget.Core.Interfaces.Services;
    using MyBudget.Core.Interfaces.UseCases;
    using MyBudget.Core.Services;
    using MyBudget.Core.UseCases;

    public static class Setup
    {
        public static IServiceCollection AddDomainUseCase(this IServiceCollection services)
        {
            services.AddScoped<IExpenseUseCase, ExpenseUseCase>();
            services.AddScoped<ICategoryUseCase, CategoryUseCase>();
            services.AddScoped<ISubCategoryUseCase, SubCategoryUseCase>();
            services.AddScoped<IIncomeUseCase, IncomeUseCase>();

            return services;
        }

        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<ICacheService, CacheService>();

            return services;
        }
    }
}
