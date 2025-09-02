namespace MyBudget.Domain
{
    using Microsoft.Extensions.DependencyInjection;
    using MyBudget.Domain.Interfaces.Services;
    using MyBudget.Domain.Interfaces.UseCases;
    using MyBudget.Domain.Services;
    using MyBudget.Domain.UseCases;
    using MyBudget.Domain.Interfaces.UseCases;

    public static class Setup
    {
        public static IServiceCollection AddDomainUseCase(this IServiceCollection services)
        {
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
